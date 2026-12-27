using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using UniversityManagement.Api.Entities.Audit;
using UniversityManagement.Api.Services.CurrentUser;

namespace UniversityManagement.Api.Data.Audit;

/// <summary>
/// Writes every insert, update and delete to the audit log, in the same transaction as the change itself:
/// <see cref="AppDbContext"/> opens one for every save.
/// Old values come from the change tracker, so load an entity before changing or removing it.
/// <c>ExecuteUpdate</c>, <c>ExecuteDelete</c> and raw SQL are not seen here.
/// </summary>
public class AuditInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    private readonly Dictionary<DbContext, PendingAudit> _pending = [];

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        // Remembered now: old values are gone once the save succeeds.
        if (eventData.Context is { } context && PendingAudit.Capture(context) is { } pending)
        {
            _pending[context] = pending;
        }

        return ValueTask.FromResult(result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context
            && _pending.Remove(context, out var pending)
            && AddLog(context, pending))
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    public override Task SaveChangesFailedAsync(
        DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        Discard(eventData.Context);
        return Task.CompletedTask;
    }

    public override Task SaveChangesCanceledAsync(
        DbContextEventData eventData, CancellationToken cancellationToken = default)
    {
        Discard(eventData.Context);
        return Task.CompletedTask;
    }

    private bool AddLog(DbContext context, PendingAudit pending)
    {
        // Normally done already; without it the second save would repeat the first one.
        context.ChangeTracker.AcceptAllChanges();

        var log = new AuditLog { UserId = currentUser.UserId, IpAddress = currentUser.IpAddress };
        foreach (var entry in pending.Describe())
        {
            log.Entries.Add(entry);
        }

        if (log.Entries.Count == 0)
        {
            return false;
        }

        context.Add(log);
        return true;
    }

    private void Discard(DbContext? context)
    {
        if (context is not null)
        {
            _pending.Remove(context);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using university_schedule_api.Entities.Audit;
using university_schedule_api.Services.CurrentUser;

namespace university_schedule_api.Data.Audit;

/// <summary>
/// Writes every insert, update and delete to the audit log, in the same transaction as the change itself.
/// Old values come from the change tracker, so load an entity before changing or removing it.
/// <c>ExecuteUpdate</c>, <c>ExecuteDelete</c> and raw SQL are not seen here.
/// </summary>
public class AuditInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    private readonly Dictionary<DbContext, PendingAudit> _pending = [];

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (Capture(eventData.Context) is { } pending && eventData.Context!.Database.CurrentTransaction is null)
        {
            pending.Transaction = eventData.Context.Database.BeginTransaction();
        }

        return result;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (Capture(eventData.Context) is { } pending && eventData.Context!.Database.CurrentTransaction is null)
        {
            pending.Transaction = await eventData.Context.Database.BeginTransactionAsync(cancellationToken);
        }

        return result;
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        if (eventData.Context is { } context && _pending.Remove(context, out var pending))
        {
            using var transaction = pending.Transaction;
            if (AddLog(context, pending))
            {
                context.SaveChanges();
            }

            transaction?.Commit();
        }

        return result;
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context && _pending.Remove(context, out var pending))
        {
            // Disposing an uncommitted transaction rolls it back.
            await using var transaction = pending.Transaction;
            if (AddLog(context, pending))
            {
                await context.SaveChangesAsync(cancellationToken);
            }

            if (transaction is not null)
            {
                await transaction.CommitAsync(cancellationToken);
            }
        }

        return result;
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData) => Discard(eventData.Context);

    public override Task SaveChangesFailedAsync(
        DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        Discard(eventData.Context);
        return Task.CompletedTask;
    }

    public override void SaveChangesCanceled(DbContextEventData eventData) => Discard(eventData.Context);

    public override Task SaveChangesCanceledAsync(
        DbContextEventData eventData, CancellationToken cancellationToken = default)
    {
        Discard(eventData.Context);
        return Task.CompletedTask;
    }

    /// <summary>Remembers what is about to change; old values are gone once the save succeeds.</summary>
    private PendingAudit? Capture(DbContext? context) =>
        context is not null && PendingAudit.Capture(context) is { } pending ? _pending[context] = pending : null;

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
        if (context is not null && _pending.Remove(context, out var pending))
        {
            pending.Transaction?.Dispose();
        }
    }
}

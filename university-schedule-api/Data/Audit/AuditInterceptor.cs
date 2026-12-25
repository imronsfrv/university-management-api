using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using university_schedule_api.Attributes;
using university_schedule_api.Entities.Access;
using university_schedule_api.Entities.Audit;
using university_schedule_api.Enums;
using university_schedule_api.Services.CurrentUser;

namespace university_schedule_api.Data.Audit;

/// <summary>
/// Writes every insert, update and delete to the audit log, in the same transaction as the change itself.
/// Old values come from the change tracker, so load an entity before changing or removing it.
/// <c>ExecuteUpdate</c>, <c>ExecuteDelete</c> and raw SQL are not seen here.
/// </summary>
public class AuditInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    private const string Mask = "******";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly Dictionary<DbContext, Pending> _pending = [];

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

    private void Discard(DbContext? context)
    {
        if (context is not null && _pending.Remove(context, out var pending))
        {
            pending.Transaction?.Dispose();
        }
    }

    /// <summary>Remembers what is about to change; old values are gone once the save succeeds.</summary>
    private Pending? Capture(DbContext? context)
    {
        if (context is null)
        {
            return null;
        }

        context.ChangeTracker.DetectChanges();

        var items = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not (AuditLog or AuditLogEntry))
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => new Item(e, e.State, e.State == EntityState.Added ? null : Describe(e, e.State)))
            .Where(i => i.Entry.State != EntityState.Modified || i.Record is not null)
            .ToList();

        if (items.Count == 0)
        {
            return null;
        }

        return _pending[context] = new Pending(items);
    }

    private bool AddLog(DbContext context, Pending pending)
    {
        // Normally done already; without it the second save would repeat the first one.
        context.ChangeTracker.AcceptAllChanges();

        var log = new AuditLog { UserId = currentUser.UserId, IpAddress = currentUser.IpAddress };
        foreach (var item in pending.Items)
        {
            // Added rows are described only now, when the database has given them their ids.
            if ((item.Record ?? Describe(item.Entry, item.State)) is { } record)
            {
                log.Entries.Add(record);
            }
        }

        if (log.Entries.Count == 0)
        {
            return false;
        }

        context.Add(log);
        return true;
    }

    private static AuditLogEntry? Describe(EntityEntry entry, EntityState state)
    {
        var key = entry.Metadata.FindPrimaryKey()!.Properties;
        var singleKey = key is [{ } only] && only.ClrType == typeof(int) ? only : null;
        var changes = new List<AuditChange>();
        var changedSomething = false;
        var operation = state switch
        {
            EntityState.Added => AuditOperation.Added,
            EntityState.Deleted => AuditOperation.Deleted,
            _ => AuditOperation.Modified
        };

        foreach (var property in entry.Properties)
        {
            if (property.Metadata == singleKey)
            {
                continue;
            }

            var oldValue = state == EntityState.Added ? null : property.OriginalValue;
            var newValue = state == EntityState.Deleted ? null : property.CurrentValue;

            if (state == EntityState.Modified)
            {
                var changed = property.IsModified && !property.Metadata.GetValueComparer().Equals(oldValue, newValue);
                changedSomething |= changed;

                // A composite key is always listed: without it the record cannot be identified.
                if (!changed && !property.Metadata.IsPrimaryKey())
                {
                    continue;
                }

                // Users are deactivated instead of deleted.
                if (changed && entry.Entity is User && property.Metadata.Name == nameof(User.IsActive) && newValue is false)
                {
                    operation = AuditOperation.Deleted;
                }
            }
            else if (oldValue is null && newValue is null)
            {
                continue;
            }

            if (property.Metadata.PropertyInfo?.IsDefined(typeof(AuditMaskedAttribute)) == true)
            {
                oldValue = oldValue is null ? null : Mask;
                newValue = newValue is null ? null : Mask;
            }

            changes.Add(new AuditChange(JsonNamingPolicy.CamelCase.ConvertName(property.Metadata.Name), oldValue, newValue));
        }

        if (state == EntityState.Modified && !changedSomething)
        {
            return null;
        }

        return new AuditLogEntry
        {
            Operation = operation,
            EntityName = entry.Metadata.ClrType.Name,
            EntityId = singleKey is null ? null : (int?)entry.Property(singleKey.Name).CurrentValue,
            TargetUserId = TargetUserId(entry),
            Changes = JsonSerializer.Serialize(changes, Json)
        };
    }

    /// <summary>Whose account the change is about: the user itself, or anything that has a UserId.</summary>
    private static int? TargetUserId(EntityEntry entry)
    {
        if (entry.Entity is User user)
        {
            return user.Id;
        }

        return entry.Metadata.FindProperty("UserId") is null ? null : (int?)entry.Property("UserId").CurrentValue;
    }

    private sealed record Item(EntityEntry Entry, EntityState State, AuditLogEntry? Record);

    private sealed class Pending(List<Item> items)
    {
        public List<Item> Items { get; } = items;
        public IDbContextTransaction? Transaction { get; set; }
    }
}

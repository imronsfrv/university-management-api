using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using university_schedule_api.Entities.Audit;

namespace university_schedule_api.Data.Audit;

/// <summary>The changes of one save, held between "about to save" and "saved".</summary>
internal sealed class PendingAudit
{
    private readonly List<Item> _items;

    private PendingAudit(List<Item> items) => _items = items;

    public IDbContextTransaction? Transaction { get; set; }

    /// <summary>Null when there is nothing to log.</summary>
    public static PendingAudit? Capture(DbContext context)
    {
        context.ChangeTracker.DetectChanges();

        var items = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not (AuditLog or AuditLogEntry))
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => new Item(
                e, e.State, e.State == EntityState.Added ? null : AuditEntryFactory.Create(e, e.State)))
            .Where(i => i.State != EntityState.Modified || i.Record is not null)
            .ToList();

        return items.Count == 0 ? null : new PendingAudit(items);
    }

    // Added rows are described only now, when the database has given them their ids.
    public IEnumerable<AuditLogEntry> Describe() => _items
        .Select(i => i.Record ?? AuditEntryFactory.Create(i.Entry, i.State))
        .OfType<AuditLogEntry>();

    private sealed record Item(EntityEntry Entry, EntityState State, AuditLogEntry? Record);
}

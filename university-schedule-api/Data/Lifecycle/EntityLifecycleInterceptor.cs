using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using university_schedule_api.Entities.Common;

namespace university_schedule_api.Data.Lifecycle;

/// <summary>
/// Sets the creation and change dates, turns a removal into a soft delete and keeps links valid.
/// Must run before the audit interceptor.
/// </summary>
public class EntityLifecycleInterceptor(TimeProvider time) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
        throw new NotSupportedException("Use SaveChangesAsync.");

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context)
        {
            context.ChangeTracker.DetectChanges();

            // The database cannot check these: for it a deleted record still exists.
            await ReferenceGuard.EnsureNotInUseAsync(context, cancellationToken);
            await ReferenceGuard.EnsureReferencesExistAsync(context, cancellationToken);

            Stamp(context);
        }

        return result;
    }

    private void Stamp(DbContext context)
    {
        // Whole seconds, as the datetime2(0) columns store them.
        var now = time.GetUtcNow().UtcDateTime;
        now = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond));

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    break;
                case EntityState.Modified when HasRealChanges(entry):
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    entry.Property(e => e.UpdatedAt).CurrentValue = now;
                    break;
                case EntityState.Deleted:
                    // Edits made before the removal are dropped.
                    entry.CurrentValues.SetValues(entry.OriginalValues);
                    entry.State = EntityState.Unchanged;
                    entry.Property(e => e.IsDeleted).CurrentValue = true;
                    entry.Property(e => e.UpdatedAt).CurrentValue = now;
                    break;
            }
        }
    }

    private static bool HasRealChanges(EntityEntry entry) => entry.Properties.Any(p =>
        p.IsModified && !p.Metadata.GetValueComparer().Equals(p.OriginalValue, p.CurrentValue));
}

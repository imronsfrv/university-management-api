using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Audit;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;

namespace UniversityManagement.Api.Data.Lifecycle;

/// <summary>
/// With soft delete the foreign keys no longer protect the data, so the same rules are checked here.
/// The checks run just before the save and in its transaction, under <see cref="ReferenceLocks"/>.
/// </summary>
internal static class ReferenceGuard
{
    // Technical records that never keep anything from being deleted.
    private static readonly Type[] DoNotBlock = [typeof(AuditLog), typeof(AuditLogEntry), typeof(RefreshToken)];

    private static readonly MethodInfo CountReferencing = Method(nameof(CountReferencingAsync));
    private static readonly MethodInfo CountExisting = Method(nameof(CountExistingAsync));

    public static async Task EnsureAsync(DbContext context, CancellationToken cancellationToken)
    {
        var deleted = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Deleted).ToList();
        var links = context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .Where(e => !DoNotBlock.Contains(e.Metadata.ClrType))
            .SelectMany(ChangedLinks)
            .ToList();

        await ReferenceLocks.AcquireAsync(
            context,
            deleted.Where(e => e.Entity is BaseEntity).Select(e => (e.Metadata.ClrType, ((BaseEntity)e.Entity).Id)),
            links,
            cancellationToken);
        await EnsureNotInUseAsync(context, deleted, cancellationToken);
        await EnsureReferencesExistAsync(context, deleted, links, cancellationToken);
    }

    /// <summary>A record that others point to cannot be removed, unless they are removed with it.</summary>
    private static async Task EnsureNotInUseAsync(
        DbContext context, IReadOnlyList<EntityEntry> deleted, CancellationToken cancellationToken)
    {
        foreach (var entry in deleted.Where(e => e.Entity is BaseEntity))
        {
            var id = ((BaseEntity)entry.Entity).Id;
            var references = entry.Metadata.GetReferencingForeignKeys()
                .Where(key => !DoNotBlock.Contains(key.DeclaringEntityType.ClrType));

            foreach (var key in references)
            {
                var dependent = key.DeclaringEntityType.ClrType;
                var property = key.Properties[0].Name;
                var removedToo = deleted.Count(e =>
                    e.Metadata.ClrType == dependent && Equals(e.Property(property).OriginalValue, id));

                if (await InvokeAsync(CountReferencing, dependent, context, property, id, cancellationToken) > removedToo)
                {
                    throw AppException.Conflict(ErrorKeys.RecordInUse);
                }
            }
        }
    }

    /// <summary>A new or changed link must not lead to a deleted or missing record.</summary>
    private static async Task EnsureReferencesExistAsync(
        DbContext context,
        IReadOnlyList<EntityEntry> deleted,
        IReadOnlyList<(Type Principal, int Id)> links,
        CancellationToken cancellationToken)
    {
        foreach (var group in links.GroupBy(link => link.Principal, link => link.Id))
        {
            var ids = group.Distinct().ToList();
            var removedNow = deleted.Any(e =>
                e.Entity is BaseEntity entity && e.Metadata.ClrType == group.Key && ids.Contains(entity.Id));

            if (removedNow || await InvokeAsync(CountExisting, group.Key, context, ids, cancellationToken) < ids.Count)
            {
                throw AppException.BadRequest(ErrorKeys.RelatedNotFound);
            }
        }
    }

    private static IEnumerable<(Type Principal, int Id)> ChangedLinks(EntityEntry entry)
    {
        foreach (var key in entry.Metadata.GetForeignKeys())
        {
            var principal = key.PrincipalEntityType.ClrType;
            var property = entry.Property(key.Properties[0].Name);
            var changed = entry.State == EntityState.Added
                || property.IsModified && !Equals(property.OriginalValue, property.CurrentValue);

            // A temporary value means the other record is being added by this same save.
            if (changed && !property.IsTemporary && property.CurrentValue is int id
                && typeof(BaseEntity).IsAssignableFrom(principal))
            {
                yield return (principal, id);
            }
        }
    }

    // Both queries skip deleted records thanks to the query filters.
    private static Task<int> CountReferencingAsync<T>(
        DbContext context, string property, int id, CancellationToken cancellationToken) where T : class =>
        context.Set<T>().CountAsync(e => EF.Property<int?>(e, property) == id, cancellationToken);

    private static Task<int> CountExistingAsync<T>(
        DbContext context, List<int> ids, CancellationToken cancellationToken) where T : BaseEntity =>
        context.Set<T>().CountAsync(e => ids.Contains(e.Id), cancellationToken);

    private static MethodInfo Method(string name) =>
        typeof(ReferenceGuard).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)!;

    private static Task<int> InvokeAsync(MethodInfo method, Type entity, params object[] arguments) =>
        (Task<int>)method.MakeGenericMethod(entity).Invoke(null, arguments)!;
}

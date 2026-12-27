using System.Reflection;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Audit;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Data.Audit;

/// <summary>Turns one tracked entity into its audit record.</summary>
internal static class AuditEntryFactory
{
    private const string Mask = "******";

    /// <summary>Null for a "modified" entity in which no value actually differs.</summary>
    public static AuditLogEntry? Create(EntityEntry entry, EntityState state)
    {
        if (state == EntityState.Modified && IsSoftDelete(entry))
        {
            state = EntityState.Deleted;
        }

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
            // The deletion flag is noise in a new or removed record; its change is shown when one is restored.
            if (property.Metadata == singleKey
                || IsMarked<AuditIgnoreAttribute>(property)
                || property.Metadata.Name == nameof(IEntity.IsDeleted) && state != EntityState.Modified)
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
            }
            else if (oldValue is null && newValue is null)
            {
                continue;
            }

            if (IsMarked<AuditMaskedAttribute>(property))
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
            Changes = AuditJson.Serialize(changes)
        };
    }

    private static bool IsSoftDelete(EntityEntry entry) =>
        entry.Entity is IEntity { IsDeleted: true } && entry.Property(nameof(IEntity.IsDeleted)).OriginalValue is false;

    private static bool IsMarked<TAttribute>(PropertyEntry property) where TAttribute : Attribute =>
        property.Metadata.PropertyInfo?.IsDefined(typeof(TAttribute)) == true;

    /// <summary>Whose account the change is about: the user itself, or anything that has a UserId.</summary>
    private static int? TargetUserId(EntityEntry entry)
    {
        if (entry.Entity is User user)
        {
            return user.Id;
        }

        // Sessions are not account changes, although they belong to a user.
        return entry.Entity is RefreshToken || entry.Metadata.FindProperty("UserId") is null ? null : (int?)entry.Property("UserId").CurrentValue;
    }
}

using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Access.Permissions;

public class UserAccessProvider(AppDbContext db) : IUserAccessProvider
{
    public async Task<UserAccess?> FindAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId && u.IsActive)
            .Select(u => new
            {
                u.Login,
                u.DisplayName,
                u.TeacherId,
                u.StudentId,
                Roles = u.UserRoles.Select(r => new UserRoleInfo(r.Role.Name, r.Role.Title, r.FacultyId)).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return null;
        }

        var grants = await GrantsAsync([userId], cancellationToken);
        return new UserAccess(
            userId, user.Login, user.DisplayName, user.Roles, grants[userId].ToList(), user.TeacherId, user.StudentId);
    }

    public async Task<ILookup<int, PermissionGrant>> GrantsAsync(
        IReadOnlyCollection<int> userIds, CancellationToken cancellationToken)
    {
        var fromRoles = await db.UserRoles
            .AsNoTracking()
            .Where(r => userIds.Contains(r.UserId))
            .SelectMany(r => r.Role.RolePermissions.Select(p => new GrantRow(
                r.UserId, p.Permission.Name, p.Scope, r.FacultyId)))
            .ToListAsync(cancellationToken);

        var personal = await db.UserPermissions
            .AsNoTracking()
            .Where(p => userIds.Contains(p.UserId))
            .Select(p => new GrantRow(p.UserId, p.Permission.Name, p.Scope, p.FacultyId))
            .ToListAsync(cancellationToken);

        return fromRoles
            .Concat(personal)
            .Concat(await SuperAdminRowsAsync(userIds, cancellationToken))
            .Where(row => IsUsable(row.Scope, row.FacultyId))
            .Select(row => (row.UserId, Grant: ToGrant(row.Permission, row.Scope, row.FacultyId)))
            .Distinct()
            .ToLookup(row => row.UserId, row => row.Grant);
    }

    public async Task<IReadOnlyList<PermissionGrant>?> RoleGrantsAsync(
        int roleId, int? facultyId, CancellationToken cancellationToken)
    {
        var role = await db.Roles
            .AsNoTracking()
            .Where(r => r.Id == roleId)
            .Select(r => new
            {
                r.Name,
                Permissions = r.RolePermissions.Select(p => new { p.Permission.Name, p.Scope }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (role?.Name == RoleNames.SuperAdmin)
        {
            return [PermissionGrant.Everything];
        }

        return role?.Permissions
            .Where(p => IsUsable(p.Scope, facultyId))
            .Select(p => ToGrant(p.Name, p.Scope, facultyId))
            .ToList();
    }

    /// <summary>Every permission of the table, so that the caller sees them all in the list of rights.</summary>
    private async Task<IReadOnlyList<GrantRow>> SuperAdminRowsAsync(
        IReadOnlyCollection<int> userIds, CancellationToken cancellationToken)
    {
        var superAdmins = await db.UserRoles
            .AsNoTracking()
            .Where(r => userIds.Contains(r.UserId) && r.Role.Name == RoleNames.SuperAdmin)
            .Select(r => r.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);
        if (superAdmins.Count == 0)
        {
            return [];
        }

        var permissions = await db.Permissions.Select(p => p.Name).ToListAsync(cancellationToken);
        permissions.Add(PermissionGrant.Everything.Permission);
        return superAdmins
            .SelectMany(userId => permissions.Select(
                name => new GrantRow(userId, name, PermissionScope.All, null)))
            .ToList();
    }

    // A faculty right without a faculty gives nothing.
    private static bool IsUsable(PermissionScope scope, int? facultyId) =>
        scope != PermissionScope.Faculty || facultyId is not null;

    private static PermissionGrant ToGrant(string permission, PermissionScope scope, int? facultyId) =>
        new(permission, scope, scope == PermissionScope.Faculty ? facultyId : null);

    private sealed record GrantRow(int UserId, string Permission, PermissionScope Scope, int? FacultyId);
}

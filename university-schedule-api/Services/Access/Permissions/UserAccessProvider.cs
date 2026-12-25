using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.Enums;

namespace university_schedule_api.Services.Access.Permissions;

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
                Roles = u.UserRoles.Select(r => new
                {
                    r.Role.Name,
                    r.Role.Title,
                    r.FacultyId,
                    Permissions = r.Role.RolePermissions.Select(p => new { p.Permission.Name, p.Scope }).ToList()
                }).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return null;
        }

        // A faculty right without a faculty gives nothing.
        var grants = user.Roles.SelectMany(role => role.Permissions
            .Where(p => p.Scope != PermissionScope.Faculty || role.FacultyId is not null)
            .Select(p => new PermissionGrant(
                p.Name, p.Scope, p.Scope == PermissionScope.Faculty ? role.FacultyId : null)));

        return new UserAccess(
            userId,
            user.Login,
            user.DisplayName,
            user.Roles.Select(r => new UserRoleInfo(r.Name, r.Title, r.FacultyId)).ToList(),
            grants.Distinct().ToList());
    }
}

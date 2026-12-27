using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Access.Users;

/// <summary>The list of users and one user. Deleted ones can be read, so that the audit log can name them.</summary>
public class UserService(AppDbContext db, UserPolicy policy, IUserAccessProvider access, TimeProvider time)
    : ReadService<User, UserDto, UserQuery>(db)
{
    protected override Expression<Func<User, UserDto>> Projection
    {
        get
        {
            var now = time.GetUtcNow().UtcDateTime;
            return u => new UserDto(
                u.Id,
                u.Login,
                u.DisplayName,
                u.IsActive,
                u.IsDeleted,
                u.LockedUntil != null && u.LockedUntil > now,
                u.TeacherId,
                u.StudentId,
                u.CreatedAt,
                u.UserRoles
                    .Where(r => !r.IsDeleted)
                    .OrderBy(r => r.RoleId)
                    .Select(r => new UserRoleDto(
                        r.RoleId,
                        r.Role.Name,
                        r.Role.Title,
                        r.FacultyId,
                        r.Faculty == null ? null : r.Faculty.Name))
                    .ToList(),
                u.UserPermissions
                    .Where(p => !p.IsDeleted)
                    .OrderBy(p => p.Permission.Name)
                    .Select(p => new UserPermissionDto(
                        p.PermissionId,
                        p.Permission.Name,
                        p.Permission.Description,
                        p.Scope,
                        p.FacultyId,
                        p.Faculty == null ? null : p.Faculty.Name))
                    .ToList());
        }
    }

    protected override SortMap<User> Sorting { get; } = new SortMap<User>()
        .Add("login", u => u.Login)
        .Add("displayName", u => u.DisplayName)
        .Add("createdAt", u => u.CreatedAt);

    protected override IQueryable<User> Scope(IQueryable<User> query) => query.IgnoreQueryFilters();

    protected override IQueryable<User> Filter(IQueryable<User> query, UserQuery request)
    {
        if (!request.IncludeDeleted)
        {
            query = query.Where(u => !u.IsDeleted);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(u => u.Login.Contains(request.Search) || u.DisplayName.Contains(request.Search));
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(u => u.IsActive == active);
        }

        return request.RoleId is { } roleId
            ? query.Where(u => u.UserRoles.Any(r => r.RoleId == roleId && !r.IsDeleted))
            : query;
    }

    protected override async Task<IReadOnlyList<UserDto>> CompleteAsync(
        IReadOnlyList<UserDto> items, CancellationToken cancellationToken)
    {
        var grants = await access.GrantsAsync(items.Select(u => u.Id).ToList(), cancellationToken);
        return items.Select(u => u with { Actions = policy.ActionsFor(u, grants[u.Id]) }).ToList();
    }
}

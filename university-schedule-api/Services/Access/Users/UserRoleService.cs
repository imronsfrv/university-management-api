using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Access;
using university_schedule_api.Entities.Access;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;
using university_schedule_api.Services.Access.Permissions;

namespace university_schedule_api.Services.Access.Users;

public class UserRoleService(AppDbContext db, UserPolicy policy, IUserAccessProvider access)
{
    public async Task SetAsync(int userId, SetRolesRequest request, CancellationToken cancellationToken)
    {
        policy.EnsureMayGrantRights();
        var user = await db.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw AppException.NotFound();
        policy.EnsureNotSelf(userId);
        await policy.EnsureCanManageAsync(userId, cancellationToken);

        await ApplyAsync(user, request.Roles, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Makes the roles of a loaded or new user match the list. The caller saves.</summary>
    public async Task ApplyAsync(
        User user, IReadOnlyList<RoleAssignment> requested, CancellationToken cancellationToken)
    {
        var wanted = requested.Distinct().ToList();
        var current = user.UserRoles.Where(r => !r.IsDeleted).ToList();

        foreach (var assignment in wanted.Where(w => !current.Any(r => Same(r, w))))
        {
            await EnsureCanGiveAsync(assignment, cancellationToken);
            user.UserRoles.Add(new UserRole { RoleId = assignment.RoleId, FacultyId = assignment.FacultyId });
        }

        foreach (var role in current.Where(r => !wanted.Any(w => Same(r, w))))
        {
            db.Remove(role);
        }
    }

    private async Task EnsureCanGiveAsync(RoleAssignment assignment, CancellationToken cancellationToken)
    {
        var role = await db.Roles.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == assignment.RoleId, cancellationToken)
            ?? throw AppException.BadRequest(ErrorKeys.RelatedNotFound);

        if (role.RequiresFaculty != assignment.FacultyId.HasValue)
        {
            var message = role.RequiresFaculty
                ? $"Для роли «{role.Title}» нужно указать факультет"
                : $"Роль «{role.Title}» не привязывается к факультету";
            throw new ValidationException([new ValidationFailure("Roles", message)]);
        }

        policy.EnsureCovers(
            await access.RoleGrantsAsync(assignment.RoleId, assignment.FacultyId, cancellationToken) ?? []);
    }

    private static bool Same(UserRole role, RoleAssignment assignment) =>
        role.RoleId == assignment.RoleId && role.FacultyId == assignment.FacultyId;
}

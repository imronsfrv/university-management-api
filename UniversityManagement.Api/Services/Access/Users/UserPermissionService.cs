using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Access.Users;

/// <summary>Personal rights of a user. They only add to the rights of the roles.</summary>
public class UserPermissionService(AppDbContext db, UserPolicy policy, IValidator<SetPermissionsRequest> validator)
{
    public async Task SetAsync(int userId, SetPermissionsRequest request, CancellationToken cancellationToken)
    {
        policy.EnsureMayGrantRights();
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var user = await db.Users.Include(u => u.UserPermissions)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw AppException.NotFound();
        policy.EnsureNotSelf(userId);
        await policy.EnsureCanManageAsync(userId, cancellationToken);

        var wanted = request.Permissions.Distinct().ToList();
        var current = user.UserPermissions.ToList();

        foreach (var assignment in wanted.Where(w => !current.Any(p => Same(p, w))))
        {
            await EnsureCanGiveAsync(assignment, cancellationToken);
            user.UserPermissions.Add(new UserPermission
            {
                PermissionId = assignment.PermissionId,
                Scope = assignment.Scope,
                FacultyId = assignment.FacultyId
            });
        }

        db.RemoveRange(current.Where(p => !wanted.Any(w => Same(p, w))));
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCanGiveAsync(PermissionAssignment assignment, CancellationToken cancellationToken)
    {
        var name = await db.Permissions.Where(p => p.Id == assignment.PermissionId).Select(p => p.Name)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.BadRequest(ErrorKeys.RelatedNotFound);

        if (!PermissionNames.ScopesOf(name).Contains(assignment.Scope))
        {
            throw new ValidationException(
                [new ValidationFailure("Permissions", $"Право {name} выдаётся только на все записи")]);
        }

        policy.EnsureCovers([new PermissionGrant(name, assignment.Scope, assignment.FacultyId)]);
    }

    private static bool Same(UserPermission permission, PermissionAssignment assignment) =>
        permission.PermissionId == assignment.PermissionId
        && permission.Scope == assignment.Scope
        && permission.FacultyId == assignment.FacultyId;
}

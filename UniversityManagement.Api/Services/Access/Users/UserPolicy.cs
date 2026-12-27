using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Access.Users;

/// <summary>
/// Who may do what to whom. Nobody may manage a user who has rights the caller lacks, or give out such
/// rights; otherwise a user manager could reset an administrator's password and log in as them.
/// </summary>
public class UserPolicy(ICurrentAccess current, IUserAccessProvider access)
{
    private UserAccess Caller => current.User!;

    public bool IsSelf(int userId) => Caller.UserId == userId;

    public UserActionsDto ActionsFor(UserDto user, IEnumerable<PermissionGrant> grants)
    {
        var covered = !user.IsDeleted && grants.All(Caller.Covers);
        var manage = covered && Has(PermissionNames.UsersManage);
        var grant = covered && !IsSelf(user.Id) && Has(PermissionNames.RolesManage);

        return new UserActionsDto(
            CanEdit: manage,
            CanDelete: manage && !IsSelf(user.Id),
            CanResetPassword: manage && !IsSelf(user.Id),
            CanUnlock: manage && user.IsLocked,
            CanAssignRoles: grant,
            CanAssignPermissions: grant);
    }

    public async Task EnsureCanManageAsync(int userId, CancellationToken cancellationToken)
    {
        var grants = await access.GrantsAsync([userId], cancellationToken);
        EnsureCovers(grants[userId]);
    }

    public void EnsureCovers(IEnumerable<PermissionGrant> grants)
    {
        if (!grants.All(Caller.Covers))
        {
            throw AppException.Forbidden(ErrorKeys.HigherRights);
        }
    }

    public void EnsureNotSelf(int userId)
    {
        if (IsSelf(userId))
        {
            throw AppException.Forbidden(ErrorKeys.OwnAccount);
        }
    }

    public void EnsureMayGrantRights()
    {
        if (!Has(PermissionNames.RolesManage))
        {
            throw AppException.Forbidden();
        }
    }

    private bool Has(string permission) => Caller.Find(permission) is { All: true };
}

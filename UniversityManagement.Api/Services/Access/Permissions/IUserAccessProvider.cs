namespace UniversityManagement.Api.Services.Access.Permissions;

public interface IUserAccessProvider
{
    /// <summary>Null when the user does not exist, is deleted or is disabled.</summary>
    Task<UserAccess?> FindAsync(int userId, CancellationToken cancellationToken);

    /// <summary>The rights of the users, disabled ones included.</summary>
    Task<ILookup<int, PermissionGrant>> GrantsAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken);

    /// <summary>The rights a role would give with this faculty. Null when there is no such role.</summary>
    Task<IReadOnlyList<PermissionGrant>?> RoleGrantsAsync(
        int roleId, int? facultyId, CancellationToken cancellationToken);
}

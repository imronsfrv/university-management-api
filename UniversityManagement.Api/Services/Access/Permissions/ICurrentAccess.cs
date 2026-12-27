namespace UniversityManagement.Api.Services.Access.Permissions;

/// <summary>The rights of the caller, for one request.</summary>
public interface ICurrentAccess
{
    /// <summary>Null for an anonymous request.</summary>
    UserAccess? User { get; }

    /// <summary>
    /// What the permission of the called endpoint covers. A service overriding <c>Scope</c> filters by it.
    /// </summary>
    PermissionAccess? Granted { get; }

    void SignIn(UserAccess user);
    void Grant(PermissionAccess access);
}

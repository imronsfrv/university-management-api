using university_schedule_api.Enums;

namespace university_schedule_api.Authorization;

/// <summary>Names from the table Разрешения that the code refers to; each stage adds its own.</summary>
public static class PermissionNames
{
    public const string UsersRead = "users.read";
    public const string UsersManage = "users.manage";
    public const string RolesManage = "roles.manage";
    public const string AuditRead = "audit.read";

    // Nothing limits these records to a faculty or to "own" ones, so only the All scope makes sense.
    private static readonly string[] Unlimited = [UsersRead, UsersManage, RolesManage, AuditRead];

    public static IReadOnlyList<PermissionScope> ScopesOf(string permission) => Unlimited.Contains(permission)
        ? [PermissionScope.All]
        : [PermissionScope.All, PermissionScope.Faculty, PermissionScope.Own];
}

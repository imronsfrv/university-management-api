using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Access.Permissions;

/// <summary>Who the user is and what they may do.</summary>
public record UserAccess(
    int UserId,
    string Login,
    string DisplayName,
    IReadOnlyList<UserRoleInfo> Roles,
    IReadOnlyList<PermissionGrant> Grants,
    int? TeacherId = null,
    int? StudentId = null)
{
    public bool IsSuperAdmin => Grants.Contains(PermissionGrant.Everything);

    public PermissionAccess? Find(string permission)
    {
        // Checked before the permissions: a SuperAdmin may do everything.
        if (IsSuperAdmin)
        {
            return new PermissionAccess(true, [], false);
        }

        var grants = Grants.Where(g => g.Permission == permission).ToList();
        return grants.Count == 0
            ? null
            : new PermissionAccess(
                grants.Any(g => g.Scope == PermissionScope.All),
                grants.Where(g => g.Scope == PermissionScope.Faculty).Select(g => g.FacultyId!.Value)
                    .Distinct().Order().ToList(),
                grants.Any(g => g.Scope == PermissionScope.Own));
    }

    /// <summary>Whether this user already has at least what the grant gives.</summary>
    public bool Covers(PermissionGrant grant) => Find(grant.Permission) is { } access && (access.All || grant.Scope switch
    {
        PermissionScope.Faculty => grant.FacultyId is { } faculty && access.FacultyIds.Contains(faculty),
        PermissionScope.Own => access.Own,
        _ => false
    });
}

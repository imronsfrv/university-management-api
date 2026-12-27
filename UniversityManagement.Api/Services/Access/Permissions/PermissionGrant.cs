using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Access.Permissions;

/// <summary>One permission in one scope; the faculty is set for the Faculty scope only.</summary>
public record PermissionGrant(string Permission, PermissionScope Scope, int? FacultyId = null)
{
    /// <summary>
    /// What the SuperAdmin role gives on top of every listed permission. No other right covers it, so
    /// only a SuperAdmin can manage a SuperAdmin or give out the role.
    /// </summary>
    public static readonly PermissionGrant Everything = new("*", PermissionScope.All);
}

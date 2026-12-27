namespace UniversityManagement.Api.Services.Access.Permissions;

/// <summary>Which records one permission covers, all roles added up.</summary>
public record PermissionAccess(bool All, IReadOnlyList<int> FacultyIds, bool Own)
{
    /// <summary>Whether it covers nothing but the user's own records.</summary>
    public bool OnlyOwn => !All && FacultyIds.Count == 0;

    /// <summary>What two permissions cover together.</summary>
    public PermissionAccess Union(PermissionAccess other) =>
        new(All || other.All, FacultyIds.Union(other.FacultyIds).Order().ToList(), Own || other.Own);
}

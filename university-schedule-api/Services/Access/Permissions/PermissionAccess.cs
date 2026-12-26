namespace university_schedule_api.Services.Access.Permissions;

/// <summary>Which records one permission covers, all roles added up.</summary>
public record PermissionAccess(bool All, IReadOnlyList<int> FacultyIds, bool Own);

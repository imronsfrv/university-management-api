using university_schedule_api.Enums;

namespace university_schedule_api.Services.Access.Permissions;

/// <summary>One permission in one scope; the faculty is set for the Faculty scope only.</summary>
public record PermissionGrant(string Permission, PermissionScope Scope, int? FacultyId = null);

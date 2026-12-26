using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Access;

/// <summary>The faculty is given for the Faculty scope, and only for it.</summary>
public record PermissionAssignment(int PermissionId, PermissionScope Scope, int? FacultyId = null);

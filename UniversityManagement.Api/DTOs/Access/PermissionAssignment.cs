using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Access;

/// <summary>The faculty is given for the Faculty scope, and only for it.</summary>
public record PermissionAssignment(int PermissionId, PermissionScope Scope, int? FacultyId = null);

namespace UniversityManagement.Api.DTOs.Access;

/// <summary>The faculty is given for roles that are limited to one, and only for them.</summary>
public record RoleAssignment(int RoleId, int? FacultyId = null);

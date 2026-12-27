using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Access;

/// <summary>A personal right of a user; the rights of the roles are not listed here.</summary>
public record UserPermissionDto(
    int PermissionId, string Name, string Description, PermissionScope Scope, int? FacultyId, string? FacultyName);

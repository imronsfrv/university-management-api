using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Access;

public record RolePermissionDto(string Name, string Description, PermissionScope Scope);

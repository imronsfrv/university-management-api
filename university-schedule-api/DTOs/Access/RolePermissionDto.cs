using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Access;

public record RolePermissionDto(string Name, string Description, PermissionScope Scope);

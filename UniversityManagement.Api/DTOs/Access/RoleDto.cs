using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Access;

public record RoleDto(
    int Id, string Name, string Title, bool RequiresFaculty, IReadOnlyList<RolePermissionDto> Permissions) : IDto;

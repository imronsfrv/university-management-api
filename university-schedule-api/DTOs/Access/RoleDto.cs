using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Access;

public record RoleDto(
    int Id, string Name, string Title, bool RequiresFaculty, IReadOnlyList<RolePermissionDto> Permissions) : IDto;

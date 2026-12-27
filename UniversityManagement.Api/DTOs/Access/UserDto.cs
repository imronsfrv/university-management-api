using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Access;

public record UserDto(
    int Id,
    string Login,
    string DisplayName,
    bool IsActive,
    bool IsDeleted,
    bool IsLocked,
    int? TeacherId,
    int? StudentId,
    DateTime CreatedAt,
    IReadOnlyList<UserRoleDto> Roles,
    IReadOnlyList<UserPermissionDto> PersonalPermissions) : IDto
{
    /// <summary>What the caller may do with this user.</summary>
    public UserActionsDto Actions { get; init; } = new(false, false, false, false, false, false);
}

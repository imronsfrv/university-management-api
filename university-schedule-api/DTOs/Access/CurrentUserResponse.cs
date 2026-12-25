namespace university_schedule_api.DTOs.Access;

/// <summary>Everything the frontend needs to draw itself for the logged in user.</summary>
public record CurrentUserResponse(
    int Id,
    string Login,
    string DisplayName,
    IReadOnlyList<CurrentRoleDto> Roles,
    IReadOnlyList<CurrentPermissionDto> Permissions,
    IReadOnlyList<MenuItemDto> Menu);

namespace UniversityManagement.Api.DTOs.Access;

/// <summary>
/// Everything the frontend needs to draw itself for the logged in user. <c>TeacherId</c> and
/// <c>StudentId</c> are the cards the account is linked to.
/// </summary>
public record CurrentUserResponse(
    int Id,
    string Login,
    string DisplayName,
    int? TeacherId,
    int? StudentId,
    IReadOnlyList<CurrentRoleDto> Roles,
    IReadOnlyList<CurrentPermissionDto> Permissions,
    IReadOnlyList<MenuItemDto> Menu);

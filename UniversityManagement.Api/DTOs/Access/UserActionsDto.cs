namespace UniversityManagement.Api.DTOs.Access;

public record UserActionsDto(
    bool CanEdit,
    bool CanDelete,
    bool CanResetPassword,
    bool CanUnlock,
    bool CanAssignRoles,
    bool CanAssignPermissions);

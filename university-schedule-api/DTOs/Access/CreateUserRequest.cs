namespace university_schedule_api.DTOs.Access;

public record CreateUserRequest(
    string Login,
    string Password,
    string DisplayName,
    int? TeacherId = null,
    int? StudentId = null,
    IReadOnlyList<RoleAssignment>? Roles = null);

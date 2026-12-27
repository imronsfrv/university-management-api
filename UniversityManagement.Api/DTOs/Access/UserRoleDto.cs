namespace UniversityManagement.Api.DTOs.Access;

public record UserRoleDto(int RoleId, string Name, string Title, int? FacultyId, string? FacultyName);

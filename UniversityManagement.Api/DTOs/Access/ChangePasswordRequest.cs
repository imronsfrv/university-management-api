namespace UniversityManagement.Api.DTOs.Access;

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

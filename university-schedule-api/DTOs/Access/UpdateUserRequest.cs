namespace university_schedule_api.DTOs.Access;

public record UpdateUserRequest(string Login, string DisplayName, bool IsActive, int? TeacherId, int? StudentId);

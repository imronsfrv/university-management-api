namespace university_schedule_api.DTOs.Access;

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

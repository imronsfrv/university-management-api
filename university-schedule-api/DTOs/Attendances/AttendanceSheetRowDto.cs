using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Attendances;

/// <param name="Status">Empty while the student is not marked.</param>
public record AttendanceSheetRowDto(int StudentId, string StudentName, AttendanceStatus? Status, string? Reason);

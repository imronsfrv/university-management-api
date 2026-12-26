namespace university_schedule_api.DTOs.Attendances;

/// <summary>The list of students of one held pair with their marks.</summary>
public record AttendanceSheetDto(int LessonId, bool CanEdit, IReadOnlyList<AttendanceSheetRowDto> Students);

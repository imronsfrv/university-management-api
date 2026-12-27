namespace UniversityManagement.Api.DTOs.Attendances;

/// <summary>The list of students of one held pair with their marks.</summary>
public record AttendanceSheetDto(int LessonId, bool CanEdit, IReadOnlyList<AttendanceSheetRowDto> Students);

namespace university_schedule_api.DTOs.Attendances;

/// <summary>Only the students listed are changed; the marks of the others stay as they are.</summary>
public record AttendanceSheetRequest(IReadOnlyList<AttendanceMarkRequest> Marks);

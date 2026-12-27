namespace UniversityManagement.Api.DTOs.Attendances;

/// <summary>Only the students listed are changed; the marks of the others stay as they are.</summary>
public record AttendanceSheetRequest(IReadOnlyList<AttendanceMarkRequest> Marks);

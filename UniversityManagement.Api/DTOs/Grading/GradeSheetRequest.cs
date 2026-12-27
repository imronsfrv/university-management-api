namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>Only the students listed are changed; the results of the others stay as they are.</summary>
public record GradeSheetRequest(IReadOnlyList<GradeMarkRequest> Grades);

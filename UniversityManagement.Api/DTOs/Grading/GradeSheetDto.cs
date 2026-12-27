namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>The list of students of one assessment with their results.</summary>
public record GradeSheetDto(int AssessmentId, bool CanEdit, IReadOnlyList<GradeSheetRowDto> Students);

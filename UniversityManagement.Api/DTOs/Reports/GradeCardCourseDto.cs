using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="Hours">All the hours of the subject in the semester; empty for a coursework.</param>
/// <param name="Attempts">In the order they were taken; the last one counts.</param>
public record GradeCardCourseDto(
    int SubjectId,
    string SubjectName,
    AssessmentKind Kind,
    string ControlFormName,
    int? Hours,
    IReadOnlyList<GradeCardAttemptDto> Attempts);

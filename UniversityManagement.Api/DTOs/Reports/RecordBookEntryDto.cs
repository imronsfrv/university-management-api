using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="Hours">All the hours of the subject in the semester; empty for a coursework.</param>
/// <param name="Result">The result in words.</param>
public record RecordBookEntryDto(
    int SubjectId,
    string SubjectName,
    AssessmentKind Kind,
    string ControlFormName,
    int? Hours,
    byte? Score,
    bool? IsPassed,
    string? Result,
    DateOnly Date,
    string TeacherName);

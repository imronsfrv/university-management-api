using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>Everything a printed statement of an exam, a credit or a coursework shows.</summary>
/// <param name="Number">The number of the statement; it is the id of the assessment.</param>
/// <param name="Hours">All the hours of the subject in the semester, self-study included.</param>
/// <param name="Examiners">Who gave the results, or the teacher of the assignment until there are any.</param>
public record StatementDto(
    int Number,
    string Title,
    AssessmentKind Kind,
    byte Attempt,
    DateOnly Date,
    DateTime? ClosedAt,
    string ControlFormName,
    bool IsPassFail,
    string SubjectName,
    int Hours,
    string FacultyName,
    string SpecialtyCode,
    string SpecialtyName,
    string GroupName,
    int Course,
    string AcademicYearName,
    byte SemesterNumber,
    IReadOnlyList<string> Examiners,
    IReadOnlyList<StatementRowDto> Students,
    GradeTotalsDto Totals);

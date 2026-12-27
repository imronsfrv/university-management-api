using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>A subject or a coursework of the curriculum that the student has not passed.</summary>
/// <param name="PlanSemester">The number of the semester in the curriculum.</param>
/// <param name="SemesterId">The same semester in the academic calendar.</param>
/// <param name="LastAttempt">Empty when there has been no result at all.</param>
public record AcademicDebtDto(
    int StudentId,
    string StudentName,
    int GroupId,
    string GroupName,
    int SubjectId,
    string SubjectName,
    AssessmentKind Kind,
    byte PlanSemester,
    int? SemesterId,
    AcademicDebtReason Reason,
    byte? LastAttempt,
    DateOnly? LastDate,
    int AttemptsLeft);

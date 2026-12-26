using university_schedule_api.DTOs.Reports;
using university_schedule_api.Enums;

namespace university_schedule_api.Services.Reports;

/// <summary>A subject or a coursework of a student in one semester of the curriculum, with all the attempts.</summary>
public record StudentCourse(
    byte PlanSemester,
    string AcademicYearName,
    int SubjectId,
    string SubjectName,
    AssessmentKind Kind,
    string ControlFormName,
    int? Hours,
    IReadOnlyList<GradeCardAttemptDto> Attempts)
{
    public int Course => (PlanSemester + 1) / 2;

    /// <summary>The one that counts.</summary>
    public GradeCardAttemptDto Last => Attempts[^1];

    public bool IsPassed => Last.IsPassed == true || Last.Score >= 3;
}

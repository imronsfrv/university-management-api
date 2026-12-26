using university_schedule_api.DTOs.Grading;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Reports;

/// <summary>One column of the table.</summary>
public record GroupGradesSubjectDto(
    int SubjectId, string SubjectName, AssessmentKind Kind, string ControlFormName, GradeTotalsDto Totals);

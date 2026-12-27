using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>One column of the table.</summary>
public record GroupGradesSubjectDto(
    int SubjectId, string SubjectName, AssessmentKind Kind, string ControlFormName, GradeTotalsDto Totals);

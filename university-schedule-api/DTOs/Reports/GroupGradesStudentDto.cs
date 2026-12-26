using university_schedule_api.DTOs.Grading;

namespace university_schedule_api.DTOs.Reports;

/// <summary>One row of the table.</summary>
/// <param name="Results">One for each of the subjects, in their order; empty until there is a result.</param>
public record GroupGradesStudentDto(
    int StudentId, string StudentName, IReadOnlyList<GroupGradeDto?> Results, GradeTotalsDto Totals);

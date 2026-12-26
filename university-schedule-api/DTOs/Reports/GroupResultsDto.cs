using university_schedule_api.DTOs.Grading;

namespace university_schedule_api.DTOs.Reports;

/// <summary>The final results of all the groups in one semester, side by side.</summary>
public record GroupResultsDto(
    string AcademicYearName, byte SemesterNumber, IReadOnlyList<GroupResultsRowDto> Groups, GradeTotalsDto Totals);

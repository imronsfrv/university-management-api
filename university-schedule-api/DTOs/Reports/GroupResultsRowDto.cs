using university_schedule_api.DTOs.Grading;

namespace university_schedule_api.DTOs.Reports;

/// <param name="Course">The course the group was in that semester.</param>
public record GroupResultsRowDto(
    int GroupId, string GroupName, string FacultyName, string SpecialtyName, int Course, GradeTotalsDto Totals);

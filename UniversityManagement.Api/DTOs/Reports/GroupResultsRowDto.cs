using UniversityManagement.Api.DTOs.Grading;

namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="Course">The course the group was in that semester.</param>
public record GroupResultsRowDto(
    int GroupId, string GroupName, string FacultyName, string SpecialtyName, int Course, GradeTotalsDto Totals);

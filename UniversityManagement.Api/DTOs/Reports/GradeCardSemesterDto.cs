using UniversityManagement.Api.DTOs.Grading;

namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="PlanSemester">The number of the semester in the curriculum.</param>
public record GradeCardSemesterDto(
    byte PlanSemester,
    int Course,
    string AcademicYearName,
    IReadOnlyList<GradeCardCourseDto> Courses,
    GradeTotalsDto Totals);

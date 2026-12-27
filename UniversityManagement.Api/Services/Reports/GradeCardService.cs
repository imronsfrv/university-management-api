using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Services.Reports;

public class GradeCardService(StudentCourses courses, AcademicDebtService debts)
{
    public async Task<GradeCardDto> GetAsync(int studentId, CancellationToken cancellationToken)
    {
        var student = await courses.StudentAsync(studentId, cancellationToken);
        var all = await courses.OfAsync(studentId, cancellationToken);
        var owed = await debts.GetPageAsync(
            new AcademicDebtQuery { StudentId = studentId, PageSize = PageRequest.MaxPageSize }, cancellationToken);

        return new GradeCardDto(
            student,
            all
                .GroupBy(c => c.PlanSemester)
                .Select(semester => new GradeCardSemesterDto(
                    semester.Key,
                    semester.First().Course,
                    semester.First().AcademicYearName,
                    semester
                        .Select(c => new GradeCardCourseDto(
                            c.SubjectId, c.SubjectName, c.Kind, c.ControlFormName, c.Hours, c.Attempts))
                        .ToList(),
                    TotalsOf(semester)))
                .ToList(),
            TotalsOf(all),
            owed.Items);
    }

    private static GradeTotalsDto TotalsOf(IEnumerable<StudentCourse> courses) =>
        GradeTotals.Of(courses.Select(c => new ResultCount(c.Last.Score, c.Last.IsPassed, c.Last.IsAbsent)));
}

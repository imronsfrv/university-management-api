using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Grading;
using university_schedule_api.DTOs.Reports;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Services.Reports;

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

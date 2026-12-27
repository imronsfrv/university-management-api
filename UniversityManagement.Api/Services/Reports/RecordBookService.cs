using UniversityManagement.Api.DTOs.Reports;

namespace UniversityManagement.Api.Services.Reports;

public class RecordBookService(StudentCourses courses)
{
    public async Task<RecordBookDto> GetAsync(int studentId, CancellationToken cancellationToken)
    {
        var student = await courses.StudentAsync(studentId, cancellationToken);
        var passed = (await courses.OfAsync(studentId, cancellationToken)).Where(c => c.IsPassed);

        return new RecordBookDto(student, passed
            .GroupBy(c => c.PlanSemester)
            .Select(semester => new RecordBookSemesterDto(
                semester.Key,
                semester.First().Course,
                semester.First().AcademicYearName,
                semester
                    .Select(c => new RecordBookEntryDto(
                        c.SubjectId, c.SubjectName, c.Kind, c.ControlFormName, c.Hours,
                        c.Last.Score, c.Last.IsPassed, c.Last.Result, c.Last.Date, c.Last.TeacherName))
                    .ToList()))
            .ToList());
    }
}

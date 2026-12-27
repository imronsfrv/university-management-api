using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Grading;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>The student a report is about and all their final results.</summary>
public class StudentCourses(AppDbContext db, StudentScope scope)
{
    /// <summary>A student who is not covered by the permission looks as if they do not exist.</summary>
    public async Task<ReportStudentDto> StudentAsync(int id, CancellationToken cancellationToken) =>
        await scope.Granted
            .Where(s => s.Id == id)
            .SelectMany(s => s.Enrollments.OrderByDescending(e => e.Id).Take(1))
            .Select(e => new ReportStudentDto(
                e.StudentId,
                (e.Student.LastName + " " + e.Student.FirstName + " " + e.Student.MiddleName).Trim(),
                e.Student.Status.Name,
                e.Group.Name,
                e.Group.Course,
                e.Group.StudyForm,
                e.Group.Specialty.Department.Faculty.Name,
                e.Group.Specialty.Code,
                e.Group.Specialty.Name))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw AppException.NotFound();

    /// <summary>In the order of the curriculum. What a course is follows <see cref="CourseResults"/>.</summary>
    public async Task<IReadOnlyList<StudentCourse>> OfAsync(int studentId, CancellationToken cancellationToken)
    {
        var grades = await db.Grades
            .Where(g => g.StudentId == studentId && AssessmentKinds.WithStatement.Contains(g.Assessment.Kind))
            .OrderBy(g => g.Assessment.Date).ThenBy(g => g.Assessment.Attempt).ThenBy(g => g.Id)
            .Select(g => new
            {
                g.Assessment.TeachingAssignment.CurriculumItem.Semester,
                Year = g.Assessment.TeachingAssignment.Semester.AcademicYear.Name,
                g.Assessment.TeachingAssignment.CurriculumItem.SubjectId,
                Subject = g.Assessment.TeachingAssignment.CurriculumItem.Subject.Name,
                g.Assessment.Kind,
                ControlForm = g.Assessment.ControlForm.Name,
                Item = g.Assessment.TeachingAssignment.CurriculumItem,
                g.Assessment.Attempt,
                g.Assessment.Date,
                g.Score,
                g.IsPassed,
                g.IsAbsent,
                Teacher = (g.Teacher.LastName + " " + g.Teacher.FirstName + " " + g.Teacher.MiddleName).Trim()
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return grades
            .GroupBy(g => (g.Semester, g.SubjectId, g.Kind))
            .Select(course =>
            {
                var last = course.Last();
                var item = last.Item;
                return new StudentCourse(
                    last.Semester,
                    last.Year,
                    last.SubjectId,
                    last.Subject,
                    last.Kind,
                    last.ControlForm,
                    last.Kind == AssessmentKind.Coursework
                        ? null
                        : item.LectureHours + item.PracticeHours + item.SeminarHours + item.LabHours
                            + item.ConsultationHours + item.CreditHours + item.ExamHours + item.RatingHours
                            + item.OtherHours + item.SelfStudyHours,
                    course
                        .Select(g => new GradeCardAttemptDto(
                            g.Attempt, g.Date, g.Score, g.IsPassed, g.IsAbsent,
                            GradeTexts.Of(g.Score, g.IsPassed, g.IsAbsent), g.Teacher))
                        .ToList());
            })
            .OrderBy(c => c.PlanSemester).ThenBy(c => c.Kind).ThenBy(c => c.SubjectName, StringComparer.Ordinal)
            .ToList();
    }
}

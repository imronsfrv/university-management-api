using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Grading;
using UniversityManagement.Api.Services.Students;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>
/// The table of final results of a group in one semester. It lists those in the group on the last day
/// of the semester (or today) and those who got a result in it before they left. A teacher sees only
/// the subjects they teach.
/// </summary>
public class GroupGradesReportService(
    AppDbContext db,
    CourseResults results,
    AssessmentScope scope,
    ClassRoster roster,
    ICurrentAccess current,
    ReportSemesters semesters,
    UniversityCalendar calendar)
{
    public async Task<GroupGradesDto> GetAsync(GroupGradesQuery query, CancellationToken cancellationToken)
    {
        var groupId = query.GroupId ?? throw FieldError.For("GroupId", "Укажите группу");
        var semester = await semesters.GetAsync(query.SemesterId, cancellationToken);
        var group = await db.Groups
            .Where(g => g.Id == groupId)
            .Select(g => new
            {
                g.Name,
                Faculty = g.Specialty.Department.Faculty.Name,
                g.Specialty.Department.FacultyId,
                g.Specialty.Code,
                Specialty = g.Specialty.Name,
                g.Course,
                g.AdmissionYear
            })
            .FirstOrDefaultAsync(cancellationToken) ?? throw AppException.NotFound();

        var access = current.Granted!;
        var whole = access.All || access.FacultyIds.Contains(group.FacultyId);
        var subjects = await SubjectsAsync(groupId, semester.Id, whole, cancellationToken);
        if (!whole && subjects.Count == 0)
        {
            throw AppException.NotFound();
        }

        var grades = await scope.Limit(results.Latest, access, wholeGroups: true)
            .Where(g => g.Assessment.TeachingAssignment.GroupId == groupId
                && g.Assessment.TeachingAssignment.SemesterId == semester.Id)
            .Select(g => new
            {
                g.StudentId,
                g.Assessment.TeachingAssignment.CurriculumItem.SubjectId,
                g.Assessment.Kind,
                g.Assessment.Attempt,
                g.Score,
                g.IsPassed,
                g.IsAbsent
            })
            .ToListAsync(cancellationToken);
        var cells = grades.ToDictionary(g => (g.StudentId, g.SubjectId, g.Kind));

        var graded = grades.Select(g => g.StudentId).Distinct().ToList();
        var date = calendar.Today < semester.EndDate ? calendar.Today : semester.EndDate;
        var present = roster.Group(groupId, date);
        var students = await db.Students
            .Where(s => graded.Contains(s.Id) || present.Any(p => p.Id == s.Id))
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.MiddleName).ThenBy(s => s.Id)
            .Select(s => new { s.Id, Name = (s.LastName + " " + s.FirstName + " " + s.MiddleName).Trim() })
            .ToListAsync(cancellationToken);

        return new GroupGradesDto(
            groupId,
            group.Name,
            group.Faculty,
            group.Code,
            group.Specialty,
            group.AdmissionYear is { } year ? semester.CourseOf(year) : group.Course,
            semester.YearName,
            semester.Number,
            subjects
                .Select(s => new GroupGradesSubjectDto(s.Id, s.Name, s.Kind, s.ControlForm, GradeTotals.Of(grades
                    .Where(g => g.SubjectId == s.Id && g.Kind == s.Kind)
                    .Select(g => new ResultCount(g.Score, g.IsPassed, g.IsAbsent)))))
                .ToList(),
            students
                .Select(student =>
                {
                    var row = subjects
                        .Select(s => cells.GetValueOrDefault((student.Id, s.Id, s.Kind)))
                        .Select(g => g is null
                            ? null
                            : new GroupGradeDto(g.Score, g.IsPassed, g.IsAbsent, g.Attempt,
                                GradeTexts.Of(g.Score, g.IsPassed, g.IsAbsent)))
                        .ToList();
                    return new GroupGradesStudentDto(student.Id, student.Name, row, GradeTotals.Of(row
                        .OfType<GroupGradeDto>()
                        .Select(g => new ResultCount(g.Score, g.IsPassed, g.IsAbsent))));
                })
                .ToList(),
            GradeTotals.Of(grades.Select(g => new ResultCount(g.Score, g.IsPassed, g.IsAbsent))));
    }

    /// <summary>What the group is taught in the semester, with a column more for a coursework.</summary>
    private async Task<List<SubjectColumn>> SubjectsAsync(
        int groupId, int semesterId, bool whole, CancellationToken cancellationToken)
    {
        IQueryable<CurriculumItem> items = db.CurriculumItems.Where(i =>
            i.TeachingAssignments.Any(a => a.GroupId == groupId && a.SemesterId == semesterId));
        if (!whole)
        {
            var own = current.Granted!.Own;
            var userId = current.User!.UserId;
            items = items.Where(i => own && i.TeachingAssignments.Any(a =>
                a.GroupId == groupId && db.Users.Any(u => u.Id == userId && u.TeacherId == a.TeacherId)));
        }

        var rows = await items
            .OrderBy(i => i.Subject.Name).ThenBy(i => i.SubjectId)
            .Select(i => new { i.SubjectId, i.Subject.Name, ControlForm = i.ControlForm.Name, i.HasCoursework })
            .ToListAsync(cancellationToken);

        return rows
            .Select(i => new SubjectColumn(i.SubjectId, i.Name, AssessmentKind.Final, i.ControlForm))
            .Concat(rows
                .Where(i => i.HasCoursework)
                .Select(i => new SubjectColumn(i.SubjectId, i.Name, AssessmentKind.Coursework, "Курсовая")))
            .ToList();
    }

    private sealed record SubjectColumn(int Id, string Name, AssessmentKind Kind, string ControlForm);
}

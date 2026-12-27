using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>
/// What the students of today's groups have not passed of their curriculum: the last attempt was not a
/// pass, or the semester is over without a result. A faculty permission covers the faculty's groups;
/// "own" covers the subjects a teacher teaches to the group and the debts of a student themselves.
/// </summary>
public class AcademicDebtService(
    AppDbContext db, CourseResults results, ICurrentAccess current, UniversityCalendar calendar)
{
    public Task<PagedResult<AcademicDebtDto>> GetPageAsync(
        AcademicDebtQuery request, CancellationToken cancellationToken)
    {
        var debts = Filter(
            Debts(AssessmentKind.Final, isCoursework: false)
                .Concat(Debts(AssessmentKind.Coursework, isCoursework: true)),
            request);

        return Sort(debts, request).ToPagedResultAsync(
            request,
            d => new AcademicDebtDto(
                d.StudentId,
                d.StudentName,
                d.GroupId,
                d.GroupName,
                d.SubjectId,
                d.SubjectName,
                d.IsCoursework ? AssessmentKind.Coursework : AssessmentKind.Final,
                d.PlanSemester,
                d.SemesterId,
                d.LastAttempt == null ? AcademicDebtReason.NotGraded
                    : d.IsAbsent ? AcademicDebtReason.Absent
                    : AcademicDebtReason.Failed,
                d.LastAttempt,
                d.LastDate,
                AssessmentKinds.MaxAttempts - (d.LastAttempt ?? 0)),
            cancellationToken);
    }

    private IQueryable<Debt> Debts(AssessmentKind kind, bool isCoursework)
    {
        var access = current.Granted!;
        var all = access.All;
        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var today = calendar.Today;
        var latest = results.Latest.Where(g => g.Assessment.Kind == kind);

        return
            from enrollment in db.Enrollments
            where enrollment.ExpelledOn == null
            from item in db.CurriculumItems
            where item.Curriculum.SpecialtyId == enrollment.Group.SpecialtyId
                && item.Curriculum.AdmissionYear == enrollment.Group.AdmissionYear
                && item.Curriculum.StudyForm == enrollment.Group.StudyForm
                && (!isCoursework || item.HasCoursework)
            where all
                || faculties.Contains(enrollment.Group.Specialty.Department.FacultyId)
                || own && db.Users.Any(u => u.Id == userId
                    && (u.StudentId == enrollment.StudentId
                        || item.TeachingAssignments.Any(t =>
                            t.GroupId == enrollment.GroupId && t.TeacherId == u.TeacherId)))
            // The same rule as in TeachingAssignmentRules: semesters 1 and 2 fall into the year of admission.
            from semester in db.Semesters
                .Where(s => s.Number == (item.Semester - 1) % 2 + 1
                    && s.AcademicYear.StartDate.Year
                        == item.Curriculum.AdmissionYear + (item.Semester - 1) / 2)
                .DefaultIfEmpty()
            from last in latest
                .Where(g => g.StudentId == enrollment.StudentId
                    && g.Assessment.TeachingAssignment.CurriculumItem.SubjectId == item.SubjectId
                    && g.Assessment.TeachingAssignment.CurriculumItem.Semester == item.Semester)
                .DefaultIfEmpty()
            where last != null
                ? last.IsAbsent || last.IsPassed == false || last.Score == 2
                : enrollment.Student.Status.Key == StudentStatusKey.Studying
                    && semester != null
                    && semester.EndDate < today
                    // Semesters that were over before the student came are not a debt.
                    && enrollment.Student.Enrollments.Any(e => e.EnrolledOn <= semester.EndDate)
            select new Debt
            {
                StudentId = enrollment.StudentId,
                StudentName = (enrollment.Student.LastName + " " + enrollment.Student.FirstName + " "
                    + enrollment.Student.MiddleName).Trim(),
                GroupId = enrollment.GroupId,
                GroupName = enrollment.Group.Name,
                FacultyId = enrollment.Group.Specialty.Department.FacultyId,
                SubjectId = item.SubjectId,
                SubjectName = item.Subject.Name,
                IsCoursework = isCoursework,
                PlanSemester = item.Semester,
                SemesterId = semester == null ? null : semester.Id,
                LastAttempt = last == null ? null : last.Assessment.Attempt,
                LastDate = last == null ? null : last.Assessment.Date,
                IsAbsent = last != null && last.IsAbsent
            };
    }

    private static IQueryable<Debt> Filter(IQueryable<Debt> query, AcademicDebtQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(d => d.StudentName.Contains(search) || d.SubjectName.Contains(search));
        }

        if (request.StudentId is { } studentId)
        {
            query = query.Where(d => d.StudentId == studentId);
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(d => d.GroupId == groupId);
        }

        if (request.FacultyId is { } facultyId)
        {
            query = query.Where(d => d.FacultyId == facultyId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(d => d.SubjectId == subjectId);
        }

        if (request.SemesterId is { } semesterId)
        {
            query = query.Where(d => d.SemesterId == semesterId);
        }

        return request.Reason switch
        {
            AcademicDebtReason.NotGraded => query.Where(d => d.LastAttempt == null),
            AcademicDebtReason.Absent => query.Where(d => d.IsAbsent),
            AcademicDebtReason.Failed => query.Where(d => d.LastAttempt != null && !d.IsAbsent),
            _ => query
        };
    }

    private static IOrderedQueryable<Debt> Sort(IQueryable<Debt> debts, PageRequest request)
    {
        var ordered = request.SortBy?.ToLowerInvariant() switch
        {
            null or "" or "studentname" => request.Descending
                ? debts.OrderByDescending(d => d.StudentName)
                : debts.OrderBy(d => d.StudentName),
            "groupname" => request.Descending
                ? debts.OrderByDescending(d => d.GroupName)
                : debts.OrderBy(d => d.GroupName),
            "subjectname" => request.Descending
                ? debts.OrderByDescending(d => d.SubjectName)
                : debts.OrderBy(d => d.SubjectName),
            _ => throw AppException.BadRequest(ErrorKeys.InvalidSort)
        };

        // Together these name one row, so that pages stay stable.
        return ordered.ThenBy(d => d.StudentId).ThenBy(d => d.PlanSemester).ThenBy(d => d.SubjectId)
            .ThenBy(d => d.IsCoursework);
    }

    private sealed class Debt
    {
        public int StudentId { get; init; }
        public string StudentName { get; init; } = null!;
        public int GroupId { get; init; }
        public string GroupName { get; init; } = null!;
        public int FacultyId { get; init; }
        public int SubjectId { get; init; }
        public string SubjectName { get; init; } = null!;
        public bool IsCoursework { get; init; }
        public byte PlanSemester { get; init; }
        public int? SemesterId { get; init; }
        public byte? LastAttempt { get; init; }
        public DateOnly? LastDate { get; init; }
        public bool IsAbsent { get; init; }
    }
}

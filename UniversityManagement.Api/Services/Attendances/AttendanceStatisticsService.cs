using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Attendances;

/// <summary>
/// The attendance in percent by student, group and subject, counted by the database over the marks
/// the permission covers and the filters leave.
/// </summary>
public class AttendanceStatisticsService(AppDbContext db, AttendanceScope scope, ICurrentAccess current)
{
    public Task<PagedResult<AttendanceStatisticsDto>> ByStudentAsync(
        AttendanceFilter request, CancellationToken cancellationToken) =>
        PageAsync(StudentTotals(request), request, cancellationToken);

    public Task<PagedResult<AttendanceStatisticsDto>> ByGroupAsync(
        AttendanceFilter request, CancellationToken cancellationToken) =>
        PageAsync(GroupTotals(request), request, cancellationToken);

    /// <summary>All the students at once, for a report; the filter must name a group.</summary>
    public Task<List<AttendanceStatisticsDto>> AllStudentsAsync(
        AttendanceFilter request, CancellationToken cancellationToken) =>
        Sort(StudentTotals(request), request).Select(Projection).ToListAsync(cancellationToken);

    /// <summary>All the groups at once, for a report.</summary>
    public Task<List<AttendanceStatisticsDto>> AllGroupsAsync(
        AttendanceFilter request, CancellationToken cancellationToken) =>
        Sort(GroupTotals(request), request).Select(Projection).ToListAsync(cancellationToken);

    private IQueryable<Totals> StudentTotals(AttendanceFilter request) =>
        Marks(request)
            .GroupBy(a => new { a.StudentId, a.Student.LastName, a.Student.FirstName, a.Student.MiddleName })
            .Select(g => new Totals
            {
                Id = g.Key.StudentId,
                Name = (g.Key.LastName + " " + g.Key.FirstName + " " + g.Key.MiddleName).Trim(),
                Present = g.Count(a => a.Status == AttendanceStatus.Present),
                Late = g.Count(a => a.Status == AttendanceStatus.Late),
                Absent = g.Count(a => a.Status == AttendanceStatus.Absent),
                Excused = g.Count(a => a.Status == AttendanceStatus.Excused)
            });

    private IQueryable<Totals> GroupTotals(AttendanceFilter request) =>
        Marks(request, withOwnMarks: false)
            .GroupBy(a => new { a.Lesson.ScheduleEntry.GroupId, a.Lesson.ScheduleEntry.Group.Name })
            .Select(g => new Totals
            {
                Id = g.Key.GroupId,
                Name = g.Key.Name,
                Present = g.Count(a => a.Status == AttendanceStatus.Present),
                Late = g.Count(a => a.Status == AttendanceStatus.Late),
                Absent = g.Count(a => a.Status == AttendanceStatus.Absent),
                Excused = g.Count(a => a.Status == AttendanceStatus.Excused)
            });

    public Task<PagedResult<AttendanceStatisticsDto>> BySubjectAsync(
        AttendanceFilter request, CancellationToken cancellationToken)
    {
        var rows = Marks(request)
            .GroupBy(a => new
            {
                a.Lesson.ScheduleEntry.TeachingAssignment.CurriculumItem.SubjectId,
                a.Lesson.ScheduleEntry.TeachingAssignment.CurriculumItem.Subject.Name
            })
            .Select(g => new Totals
            {
                Id = g.Key.SubjectId,
                Name = g.Key.Name,
                Present = g.Count(a => a.Status == AttendanceStatus.Present),
                Late = g.Count(a => a.Status == AttendanceStatus.Late),
                Absent = g.Count(a => a.Status == AttendanceStatus.Absent),
                Excused = g.Count(a => a.Status == AttendanceStatus.Excused)
            });

        return PageAsync(rows, request, cancellationToken);
    }

    private IQueryable<Attendance> Marks(AttendanceFilter request, bool withOwnMarks = true) =>
        scope.Limit(db.Attendances, current.Granted!, withOwnMarks).Matching(request);

    /// <summary>The search and the sorting go by what a row shows.</summary>
    private static Task<PagedResult<AttendanceStatisticsDto>> PageAsync(
        IQueryable<Totals> rows, AttendanceFilter request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            rows = rows.Where(r => r.Name.Contains(search));
        }

        return Sort(rows, request).ToPagedResultAsync(request, Projection, cancellationToken);
    }

    private static Expression<Func<Totals, AttendanceStatisticsDto>> Projection =>
        r => new AttendanceStatisticsDto(r.Id, r.Name, r.Present, r.Late, r.Absent, r.Excused);

    private static IOrderedQueryable<Totals> Sort(IQueryable<Totals> rows, PageRequest request)
    {
        Expression<Func<Totals, double>> percent =
            r => (r.Present + r.Late) * 100.0 / (r.Present + r.Late + r.Absent + r.Excused);
        var ordered = request.SortBy?.ToLowerInvariant() switch
        {
            null or "" or "name" => request.Descending
                ? rows.OrderByDescending(r => r.Name)
                : rows.OrderBy(r => r.Name),
            "percent" => request.Descending ? rows.OrderByDescending(percent) : rows.OrderBy(percent),
            _ => throw AppException.BadRequest(ErrorKeys.InvalidSort)
        };

        // The id breaks ties, so that pages stay stable.
        return ordered.ThenBy(r => r.Id);
    }

    private sealed class Totals
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public int Present { get; init; }
        public int Late { get; init; }
        public int Absent { get; init; }
        public int Excused { get; init; }
    }
}

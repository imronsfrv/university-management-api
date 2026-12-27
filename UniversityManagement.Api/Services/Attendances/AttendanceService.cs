using System.Linq.Expressions;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Attendances;

/// <summary>The marks one by one, such as the absences of a student. They are changed by pair.</summary>
public class AttendanceService(AppDbContext db, AttendanceScope scope, ICurrentAccess current)
    : ReadService<Attendance, AttendanceDto, AttendanceQuery>(db)
{
    protected override Expression<Func<Attendance, AttendanceDto>> Projection => a => new AttendanceDto(
        a.Id,
        a.LessonId,
        a.Lesson.ScheduleEntry.Date,
        a.Lesson.ScheduleEntry.PairNumber,
        a.Lesson.ScheduleEntry.TeachingAssignment.CurriculumItem.SubjectId,
        a.Lesson.ScheduleEntry.TeachingAssignment.CurriculumItem.Subject.Name,
        a.Lesson.ScheduleEntry.TeachingAssignment.LoadType,
        a.Lesson.ScheduleEntry.GroupId,
        a.Lesson.ScheduleEntry.Group.Name,
        a.StudentId,
        (a.Student.LastName + " " + a.Student.FirstName + " " + a.Student.MiddleName).Trim(),
        a.Status,
        a.Reason);

    protected override SortMap<Attendance> Sorting { get; } =
        new SortMap<Attendance>(defaultSort: "date", defaultDescending: true)
            .Add("date", a => a.Lesson.ScheduleEntry.Date, a => a.Lesson.ScheduleEntry.PairNumber)
            .Add("studentName", a => a.Student.LastName + " " + a.Student.FirstName);

    protected override IQueryable<Attendance> Scope(IQueryable<Attendance> query) =>
        scope.Limit(query, current.Granted!);

    protected override IQueryable<Attendance> Filter(IQueryable<Attendance> query, AttendanceQuery request)
    {
        query = query.Matching(request);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(a =>
                (a.Student.LastName + " " + a.Student.FirstName + " " + a.Student.MiddleName).Contains(search)
                || a.Lesson.ScheduleEntry.TeachingAssignment.CurriculumItem.Subject.Name.Contains(search));
        }

        return request.Status is { } status ? query.Where(a => a.Status == status) : query;
    }
}

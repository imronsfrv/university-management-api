using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Schedule;

/// <summary>
/// The pairs that have actually been held. A faculty permission covers those of the faculty's groups;
/// "own" covers those the teacher gave. A lecture of a stream is recorded for all its groups at once.
/// </summary>
public class LessonService(
    AppDbContext db,
    IValidator<LessonRequest> validator,
    ICurrentAccess current,
    ScheduleLock scheduleLock,
    LectureRows lectures,
    UniversityCalendar calendar)
    : ResourceService<Lesson, LessonDto, LessonQuery, LessonRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.LessonsManage;

    protected override Expression<Func<Lesson, LessonDto>> Projection => l => new LessonDto(
        l.Id,
        l.ScheduleEntryId,
        l.ScheduleEntry.Date,
        l.ScheduleEntry.PairNumber,
        l.ScheduleEntry.TeachingAssignment.CurriculumItem.SubjectId,
        l.ScheduleEntry.TeachingAssignment.CurriculumItem.Subject.Name,
        l.ScheduleEntry.TeachingAssignment.LoadType,
        l.ScheduleEntry.GroupId,
        l.ScheduleEntry.Group.Name,
        l.ScheduleEntry.Subgroup,
        l.TeacherId,
        (l.Teacher.LastName + " " + l.Teacher.FirstName + " " + l.Teacher.MiddleName).Trim(),
        l.Topic,
        l.Attendances.Any());

    protected override SortMap<Lesson> Sorting { get; } =
        new SortMap<Lesson>(defaultSort: "date", defaultDescending: true)
            .Add("date", l => l.ScheduleEntry.Date, l => l.ScheduleEntry.PairNumber)
            .Add("groupName", l => l.ScheduleEntry.Group.Name)
            .Add("teacherName", l => l.Teacher.LastName + " " + l.Teacher.FirstName);

    protected override IQueryable<Lesson> Limit(IQueryable<Lesson> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = Access.User!.UserId;
        var users = Db.Users;
        return query.Where(l =>
            faculties.Contains(l.ScheduleEntry.Group.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId && u.TeacherId == l.TeacherId));
    }

    protected override IQueryable<Lesson> Filter(IQueryable<Lesson> query, LessonQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(l => l.Topic!.Contains(search)
                || l.ScheduleEntry.TeachingAssignment.CurriculumItem.Subject.Name.Contains(search)
                || l.ScheduleEntry.Group.Name.Contains(search));
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(l => l.ScheduleEntry.GroupId == groupId);
        }

        if (request.TeacherId is { } teacherId)
        {
            query = query.Where(l => l.TeacherId == teacherId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(l => l.ScheduleEntry.TeachingAssignment.CurriculumItem.SubjectId == subjectId);
        }

        if (request.SemesterId is { } semesterId)
        {
            query = query.Where(l => l.ScheduleEntry.TeachingAssignment.SemesterId == semesterId);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(l => l.ScheduleEntry.Date >= from);
        }

        return request.DateTo is { } to ? query.Where(l => l.ScheduleEntry.Date <= to) : query;
    }

    protected override async Task<IReadOnlyList<LessonDto>> CompleteAsync(
        IReadOnlyList<LessonDto> items, CancellationToken cancellationToken)
    {
        var completed = await base.CompleteAsync(items, cancellationToken);
        return completed
            .Select(l => l.HasAttendance ? l with { Actions = l.Actions with { CanDelete = false } } : l)
            .ToList();
    }

    protected override void Apply(Lesson entity, LessonRequest request)
    {
        entity.ScheduleEntryId = request.ScheduleEntryId;
        entity.Topic = request.Topic.TrimToNull();
    }

    protected override async Task CheckAsync(Lesson entity, CancellationToken cancellationToken)
    {
        await scheduleLock.AcquireAsync(cancellationToken);
        if (entity.Id != 0 && Db.Entry(entity).Property(l => l.ScheduleEntryId).IsModified)
        {
            throw FieldError.For("ScheduleEntryId", "Отметку нельзя перенести на другую пару");
        }

        var row = await RowAsync(entity.ScheduleEntryId, cancellationToken);
        if (row.Date > calendar.Today)
        {
            throw FieldError.For("ScheduleEntryId", "Эта пара ещё не проходила");
        }

        entity.TeacherId = row.TeacherId;
        foreach (var other in await OthersAsync(row, cancellationToken))
        {
            if (other.Lesson is { } lesson)
            {
                lesson.Topic = entity.Topic;
            }
            else if (entity.Id == 0)
            {
                Db.Add(new Lesson { ScheduleEntryId = other.Id, TeacherId = other.TeacherId, Topic = entity.Topic });
            }
        }
    }

    protected override async Task RemoveDependentsAsync(Lesson entity, CancellationToken cancellationToken)
    {
        await scheduleLock.AcquireAsync(cancellationToken);
        var row = await RowAsync(entity.ScheduleEntryId, cancellationToken);
        var others = await OthersAsync(row, cancellationToken);
        var lessons = others.Where(o => o.Lesson is not null).Select(o => o.Lesson!).ToList();

        var ids = lessons.Select(l => l.Id).Append(entity.Id).ToList();
        if (await Db.Attendances.AnyAsync(a => ids.Contains(a.LessonId), cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.LessonHasAttendance);
        }

        Db.RemoveRange(lessons);
    }

    private async Task<ScheduleEntry> RowAsync(int id, CancellationToken cancellationToken) =>
        await Db.ScheduleEntries.AsNoTracking()
            .Include(e => e.TeachingAssignment.CurriculumItem)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
        ?? throw AppException.BadRequest(ErrorKeys.RelatedNotFound);

    private Task<List<ScheduleEntry>> OthersAsync(ScheduleEntry row, CancellationToken cancellationToken) =>
        lectures.OthersAsync(row.Id, row.TeachingAssignment,
            new ScheduleSlot(row.Date, row.PairNumber, row.ClassroomId, row.TeacherId), cancellationToken);
}

using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Schedule;

/// <summary>
/// The schedule. A faculty permission covers the pairs of the faculty's groups; "own" covers those
/// the teacher gives and those of the student's current group. A lecture of a stream is created,
/// moved and removed for all its groups together.
/// </summary>
public class ScheduleEntryService(
    AppDbContext db,
    IValidator<ScheduleEntryRequest> validator,
    ICurrentAccess current,
    ScheduleLock scheduleLock,
    ScheduleRules rules,
    ScheduleConflicts conflicts,
    LectureRows lectures)
    : ResourceService<ScheduleEntry, ScheduleEntryDto, ScheduleEntryQuery, ScheduleEntryRequest>(
        db, validator, current)
{
    // A Monday, to count the days of the week from.
    private static readonly DateOnly Monday = new(1900, 1, 1);

    protected override string ManagePermission => PermissionNames.ScheduleManage;

    protected override Expression<Func<ScheduleEntry, ScheduleEntryDto>> Projection
    {
        get
        {
            var bells = Db.Bells;
            return e => new ScheduleEntryDto(
                e.Id,
                e.Date,
                e.Week,
                e.PairNumber,
                bells.Where(b => b.PairNumber == e.PairNumber).Select(b => (TimeOnly?)b.StartTime).FirstOrDefault(),
                bells.Where(b => b.PairNumber == e.PairNumber).Select(b => (TimeOnly?)b.EndTime).FirstOrDefault(),
                e.TeachingAssignmentId,
                e.TeachingAssignment.SemesterId,
                e.TeachingAssignment.CurriculumItem.SubjectId,
                e.TeachingAssignment.CurriculumItem.Subject.Name,
                e.TeachingAssignment.LoadType,
                e.LessonTypeId,
                e.LessonType.Name,
                e.GroupId,
                e.Group.Name,
                e.Subgroup,
                e.TeachingAssignment.Stream,
                e.TeacherId,
                (e.Teacher.LastName + " " + e.Teacher.FirstName + " " + e.Teacher.MiddleName).Trim(),
                e.ClassroomId,
                e.Classroom.Number,
                e.Classroom.Name,
                e.Classroom.BuildingId,
                e.Classroom.Building.Name,
                e.Lesson != null ? e.Lesson.Id : null);
        }
    }

    protected override SortMap<ScheduleEntry> Sorting { get; } =
        new SortMap<ScheduleEntry>(defaultSort: "date")
            .Add("date", e => e.Date, e => e.PairNumber)
            .Add("subjectName", e => e.TeachingAssignment.CurriculumItem.Subject.Name)
            .Add("groupName", e => e.Group.Name)
            .Add("teacherName", e => e.Teacher.LastName + " " + e.Teacher.FirstName);

    /// <summary>A held pair cannot be changed, so no buttons are offered for it.</summary>
    protected override async Task<IReadOnlyList<ScheduleEntryDto>> CompleteAsync(
        IReadOnlyList<ScheduleEntryDto> items, CancellationToken cancellationToken) =>
        (await base.CompleteAsync(items, cancellationToken))
            .Select(i => i.LessonId is null ? i : i with { Actions = RecordActionsDto.None })
            .ToList();

    protected override IQueryable<ScheduleEntry> Limit(IQueryable<ScheduleEntry> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = Access.User!.UserId;
        var users = Db.Users;
        return query.Where(e =>
            faculties.Contains(e.Group.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId
                && (u.TeacherId == e.TeacherId
                    || e.Group.Enrollments.Any(x => x.StudentId == u.StudentId && x.ExpelledOn == null))));
    }

    protected override IQueryable<ScheduleEntry> Filter(IQueryable<ScheduleEntry> query, ScheduleEntryQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(e => e.TeachingAssignment.CurriculumItem.Subject.Name.Contains(search)
                || e.Group.Name.Contains(search)
                || (e.Teacher.LastName + " " + e.Teacher.FirstName + " " + e.Teacher.MiddleName).Contains(search));
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(e => e.GroupId == groupId);
        }

        if (request.Subgroup is { } subgroup)
        {
            query = query.Where(e => e.Subgroup == null || e.Subgroup == subgroup);
        }

        if (request.TeacherId is { } teacherId)
        {
            query = query.Where(e => e.TeacherId == teacherId);
        }

        if (request.ClassroomId is { } classroomId)
        {
            query = query.Where(e => e.ClassroomId == classroomId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(e => e.TeachingAssignment.CurriculumItem.SubjectId == subjectId);
        }

        if (request.SemesterId is { } semesterId)
        {
            query = query.Where(e => e.TeachingAssignment.SemesterId == semesterId);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(e => e.Date >= from);
        }

        if (request.DateTo is { } to)
        {
            query = query.Where(e => e.Date <= to);
        }

        if (request.DayOfWeek is { } day)
        {
            var offset = ((int)day + 6) % 7;
            query = query.Where(e => EF.Functions.DateDiffDay(Monday, e.Date) % 7 == offset);
        }

        return query;
    }

    protected override void Apply(ScheduleEntry entity, ScheduleEntryRequest request)
    {
        entity.TeachingAssignmentId = request.TeachingAssignmentId;
        entity.Date = request.Date;
        entity.PairNumber = request.PairNumber;
        entity.ClassroomId = request.ClassroomId;
        // Without a teacher a pair keeps its own; the rules give a new one the assigned teacher.
        entity.TeacherId = request.TeacherId ?? entity.TeacherId;
    }

    protected override async Task CheckAsync(ScheduleEntry entity, CancellationToken cancellationToken)
    {
        await scheduleLock.AcquireAsync(cancellationToken);
        var assignment = await rules.ApplyAsync(entity, cancellationToken);

        var rows = entity.Id == 0
            ? await NewRowsAsync(entity, assignment, cancellationToken)
            : await MovedRowsAsync(entity, assignment, cancellationToken);
        if (rows.Count > 0)
        {
            await conflicts.EnsureFreeAsync(rows, assignment, cancellationToken);
        }
    }

    protected override async Task RemoveDependentsAsync(ScheduleEntry entity, CancellationToken cancellationToken)
    {
        await scheduleLock.AcquireAsync(cancellationToken);
        var assignment = await Db.TeachingAssignments.AsNoTracking()
            .Include(a => a.CurriculumItem)
            .FirstAsync(a => a.Id == entity.TeachingAssignmentId, cancellationToken);
        var slot = new ScheduleSlot(entity.Date, entity.PairNumber, entity.ClassroomId, entity.TeacherId);
        var others = await lectures.OthersAsync(entity.Id, assignment, slot, cancellationToken);

        if (others.Any(o => o.Lesson is not null)
            || await Db.Lessons.AnyAsync(l => l.ScheduleEntryId == entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.LessonRecorded);
        }

        Db.RemoveRange(others);
    }

    /// <summary>The new pair, plus the rows of the other groups of its stream that are not there yet.</summary>
    private async Task<List<ScheduleEntry>> NewRowsAsync(
        ScheduleEntry entity, TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        List<ScheduleEntry> rows = [entity];
        if (assignment.Stream is not { } stream)
        {
            return rows;
        }

        var slot = new ScheduleSlot(entity.Date, entity.PairNumber, entity.ClassroomId, entity.TeacherId);
        var scheduled = (await lectures.OthersAsync(0, assignment, slot, cancellationToken))
            .Select(e => e.TeachingAssignmentId)
            .ToList();
        var missing = await Db.TeachingAssignments.AsNoTracking()
            .Where(a => a.Id != assignment.Id
                && !scheduled.Contains(a.Id)
                && a.SemesterId == assignment.SemesterId
                && a.Stream == stream
                && a.CurriculumItem.SubjectId == assignment.CurriculumItem.SubjectId)
            .ToListAsync(cancellationToken);

        foreach (var colleague in missing)
        {
            var row = new ScheduleEntry
            {
                TeachingAssignmentId = colleague.Id,
                GroupId = colleague.GroupId,
                LessonTypeId = entity.LessonTypeId,
                TeacherId = entity.TeacherId,
                ClassroomId = entity.ClassroomId,
                Date = entity.Date,
                PairNumber = entity.PairNumber,
                Week = entity.Week
            };
            Db.Add(row);
            rows.Add(row);
        }

        return rows;
    }

    /// <summary>
    /// The rows that move together with the changed one; none if nothing about the slot changed.
    /// </summary>
    private async Task<List<ScheduleEntry>> MovedRowsAsync(
        ScheduleEntry entity, TeachingAssignment assignment, CancellationToken cancellationToken)
    {
        var original = Db.Entry(entity).OriginalValues;
        if (original.GetValue<int>(nameof(ScheduleEntry.TeachingAssignmentId)) != entity.TeachingAssignmentId)
        {
            throw FieldError.For("TeachingAssignmentId",
                "Дисциплину пары сменить нельзя: удалите пару и добавьте новую");
        }

        var before = new ScheduleSlot(
            original.GetValue<DateOnly>(nameof(ScheduleEntry.Date)),
            original.GetValue<byte>(nameof(ScheduleEntry.PairNumber)),
            original.GetValue<int>(nameof(ScheduleEntry.ClassroomId)),
            original.GetValue<int>(nameof(ScheduleEntry.TeacherId)));
        if (before == new ScheduleSlot(entity.Date, entity.PairNumber, entity.ClassroomId, entity.TeacherId))
        {
            return [];
        }

        var others = await lectures.OthersAsync(entity.Id, assignment, before, cancellationToken);
        if (others.Any(o => o.Lesson is not null)
            || await Db.Lessons.AnyAsync(l => l.ScheduleEntryId == entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.LessonRecorded);
        }

        foreach (var row in others)
        {
            row.Date = entity.Date;
            row.PairNumber = entity.PairNumber;
            row.Week = entity.Week;
            row.ClassroomId = entity.ClassroomId;
            row.TeacherId = entity.TeacherId;
        }

        return [entity, .. others];
    }
}

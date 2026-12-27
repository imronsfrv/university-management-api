using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Schedule;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Attendances;

/// <summary>The journal of one held pair: its list of students is read and marked at once.</summary>
public class AttendanceSheetService(
    AppDbContext db,
    AttendanceScope scope,
    AttendanceRoster roster,
    ScheduleLock scheduleLock,
    IValidator<AttendanceSheetRequest> validator,
    ICurrentAccess current)
{
    public async Task<AttendanceSheetDto> GetAsync(int lessonId, CancellationToken cancellationToken)
    {
        var lesson = await LessonAsync(lessonId, cancellationToken);
        var rows = await roster.Of(lesson)
            .AsNoTracking()
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.MiddleName).ThenBy(s => s.Id)
            .Select(s => new AttendanceSheetRowDto(
                s.Id,
                (s.LastName + " " + s.FirstName + " " + s.MiddleName).Trim(),
                s.Attendances.Where(a => a.LessonId == lessonId)
                    .Select(a => (AttendanceStatus?)a.Status).FirstOrDefault(),
                s.Attendances.Where(a => a.LessonId == lessonId).Select(a => a.Reason).FirstOrDefault()))
            .ToListAsync(cancellationToken);

        return new AttendanceSheetDto(lessonId, await CanEditAsync(lessonId, cancellationToken), rows);
    }

    public async Task<AttendanceSheetDto> SaveAsync(
        int lessonId, AttendanceSheetRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        await using (var transaction = await db.Database.BeginTransactionAsync(cancellationToken))
        {
            // So that the pair is not removed while it is being marked.
            await scheduleLock.AcquireAsync(cancellationToken);
            var lesson = await LessonAsync(lessonId, cancellationToken);

            var ids = request.Marks.Select(m => m.StudentId).ToList();
            if (await roster.Of(lesson).CountAsync(s => ids.Contains(s.Id), cancellationToken) < ids.Count)
            {
                throw FieldError.For("Marks", "В списке этой пары есть не все указанные студенты");
            }

            var existing = await db.Attendances
                .Where(a => a.LessonId == lessonId && ids.Contains(a.StudentId))
                .ToDictionaryAsync(a => a.StudentId, cancellationToken);
            foreach (var mark in request.Marks)
            {
                Apply(lessonId, mark, existing.GetValueOrDefault(mark.StudentId));
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetAsync(lessonId, cancellationToken);
    }

    private void Apply(int lessonId, AttendanceMarkRequest mark, Attendance? attendance)
    {
        if (mark.Status is not { } status)
        {
            if (attendance is not null)
            {
                db.Remove(attendance);
            }

            return;
        }

        if (attendance is null)
        {
            attendance = new Attendance { LessonId = lessonId, StudentId = mark.StudentId };
            db.Add(attendance);
        }

        attendance.Status = status;
        attendance.Reason = mark.Reason.TrimToNull();
    }

    /// <summary>A pair that is not covered looks as if it does not exist.</summary>
    private async Task<Lesson> LessonAsync(int id, CancellationToken cancellationToken) =>
        await scope.Journals(db.Lessons.AsNoTracking(), current.Granted!)
            .Include(l => l.ScheduleEntry)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken)
        ?? throw AppException.NotFound();

    private async Task<bool> CanEditAsync(int lessonId, CancellationToken cancellationToken) =>
        current.User?.Find(PermissionNames.AttendanceManage) is { } access
        && await scope.Journals(db.Lessons, access).AnyAsync(l => l.Id == lessonId, cancellationToken);
}

using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>What students are graded for. Results are given by <see cref="GradeSheetService"/>.</summary>
public class AssessmentService(
    AppDbContext db,
    IValidator<AssessmentRequest> validator,
    ICurrentAccess current,
    AssessmentScope scope,
    AssessmentRules rules,
    GradingLock gradingLock,
    UniversityCalendar calendar)
    : ResourceService<Assessment, AssessmentDto, AssessmentQuery, AssessmentRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.GradesManage;

    protected override Expression<Func<Assessment, AssessmentDto>> Projection
    {
        get
        {
            var assessments = Db.Assessments;
            return a => new AssessmentDto(
                a.Id,
                a.TeachingAssignmentId,
                a.Kind,
                a.Name,
                a.Date,
                a.Attempt,
                a.ControlFormId,
                a.ControlForm.Name,
                a.ControlForm.IsPassFail,
                a.TeachingAssignment.CurriculumItem.SubjectId,
                a.TeachingAssignment.CurriculumItem.Subject.Name,
                a.TeachingAssignment.GroupId,
                a.TeachingAssignment.Group.Name,
                AssessmentKinds.WithStatement.Contains(a.Kind) ? null : a.TeachingAssignment.Subgroup,
                a.TeachingAssignment.TeacherId,
                (a.TeachingAssignment.Teacher.LastName + " " + a.TeachingAssignment.Teacher.FirstName + " "
                    + a.TeachingAssignment.Teacher.MiddleName).Trim(),
                a.TeachingAssignment.SemesterId,
                a.ClosedAt,
                a.Grades.Any(),
                AssessmentKinds.WithStatement.Contains(a.Kind) && assessments.Any(x => x.Kind == a.Kind
                    && x.Attempt > a.Attempt
                    && x.TeachingAssignment.CurriculumItemId == a.TeachingAssignment.CurriculumItemId
                    && x.TeachingAssignment.GroupId == a.TeachingAssignment.GroupId));
        }
    }

    protected override SortMap<Assessment> Sorting { get; } =
        new SortMap<Assessment>(defaultSort: "date", defaultDescending: true)
            .Add("date", a => a.Date)
            .Add("name", a => a.Name)
            .Add("subjectName", a => a.TeachingAssignment.CurriculumItem.Subject.Name)
            .Add("groupName", a => a.TeachingAssignment.Group.Name);

    protected override IQueryable<Assessment> Limit(IQueryable<Assessment> query, PermissionAccess access) =>
        scope.Limit(query, access);

    protected override IQueryable<Assessment> Filter(IQueryable<Assessment> query, AssessmentQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(a => a.Name.Contains(search)
                || a.TeachingAssignment.CurriculumItem.Subject.Name.Contains(search)
                || a.TeachingAssignment.Group.Name.Contains(search));
        }

        if (request.TeachingAssignmentId is { } assignmentId)
        {
            query = query.Where(a => a.TeachingAssignmentId == assignmentId);
        }

        if (request.GroupId is { } groupId)
        {
            query = query.Where(a => a.TeachingAssignment.GroupId == groupId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(a => a.TeachingAssignment.CurriculumItem.SubjectId == subjectId);
        }

        if (request.SemesterId is { } semesterId)
        {
            query = query.Where(a => a.TeachingAssignment.SemesterId == semesterId);
        }

        if (request.TeacherId is { } teacherId)
        {
            query = query.Where(a => a.TeachingAssignment.TeacherId == teacherId);
        }

        if (request.Kind is { } kind)
        {
            query = query.Where(a => a.Kind == kind);
        }

        if (request.IsClosed is { } closed)
        {
            query = query.Where(a => a.ClosedAt != null == closed);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(a => a.Date >= from);
        }

        return request.DateTo is { } to ? query.Where(a => a.Date <= to) : query;
    }

    protected override async Task<IReadOnlyList<AssessmentDto>> CompleteAsync(
        IReadOnlyList<AssessmentDto> items, CancellationToken cancellationToken)
    {
        var completed = await base.CompleteAsync(items, cancellationToken);
        var mayReopen = Access.User?.Find(PermissionNames.GradesReopen) is { All: true };
        return completed.Select(a => WithActions(a, mayReopen)).ToList();
    }

    protected override void Apply(Assessment entity, AssessmentRequest request)
    {
        entity.TeachingAssignmentId = request.TeachingAssignmentId;
        entity.Kind = request.Kind;
        entity.Date = request.Date;
        entity.Name = request.Name.TrimToNull() ?? "";
        entity.ControlFormId = request.ControlFormId ?? 0;
    }

    protected override async Task CheckAsync(Assessment entity, CancellationToken cancellationToken)
    {
        await gradingLock.AcquireAsync(cancellationToken);
        if (entity.Id != 0)
        {
            // Read again: it may have been closed while this request waited for the lock.
            await EnsureOpenAsync(entity.Id, cancellationToken);
        }

        await rules.ApplyAsync(entity, cancellationToken);
        if (entity.Id != 0)
        {
            await EnsureCanChangeAsync(entity, cancellationToken);
        }
    }

    protected override async Task RemoveDependentsAsync(Assessment entity, CancellationToken cancellationToken)
    {
        await gradingLock.AcquireAsync(cancellationToken);
        await EnsureOpenAsync(entity.Id, cancellationToken);
        if (await HasGradesAsync(entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.AssessmentHasGrades);
        }

        var assignment = await Db.TeachingAssignments.AsNoTracking()
            .FirstAsync(a => a.Id == entity.TeachingAssignmentId, cancellationToken);
        var attempt = entity.Attempt;
        if (AssessmentKinds.WithStatement.Contains(entity.Kind)
            && await rules.Attempts(entity.Kind, assignment).AnyAsync(a => a.Attempt > attempt, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.RetakeExists);
        }
    }

    private AssessmentDto WithActions(AssessmentDto assessment, bool mayReopen)
    {
        var statement = AssessmentKinds.WithStatement.Contains(assessment.Kind);
        var closed = assessment.ClosedAt is not null;
        var mayManage = assessment.Actions.CanEdit;
        var canGrade = mayManage && !closed && assessment.Date <= calendar.Today;
        return assessment with
        {
            Actions = new RecordActionsDto(
                mayManage && !closed,
                mayManage && !closed && !assessment.HasGrades && !assessment.HasRetake),
            Grading = new AssessmentActionsDto(
                canGrade,
                canGrade && statement && assessment.HasGrades,
                mayReopen && closed,
                mayManage && closed && !assessment.HasRetake && assessment.Attempt < AssessmentKinds.MaxAttempts)
        };
    }

    /// <summary>Results rely on everything but the name.</summary>
    private async Task EnsureCanChangeAsync(Assessment entity, CancellationToken cancellationToken)
    {
        var original = Db.Entry(entity).OriginalValues;
        if (original.GetValue<int>(nameof(Assessment.TeachingAssignmentId)) != entity.TeachingAssignmentId
            || !Equals(original[nameof(Assessment.Kind)], entity.Kind))
        {
            throw FieldError.For("TeachingAssignmentId",
                "Дисциплину и вид мероприятия изменить нельзя: создайте новое мероприятие");
        }

        var moved = original.GetValue<DateOnly>(nameof(Assessment.Date)) != entity.Date
            || original.GetValue<int>(nameof(Assessment.ControlFormId)) != entity.ControlFormId;
        if (moved && await HasGradesAsync(entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.AssessmentHasGrades);
        }
    }

    private async Task EnsureOpenAsync(int id, CancellationToken cancellationToken)
    {
        if (await Db.Assessments.AnyAsync(a => a.Id == id && a.ClosedAt != null, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.StatementClosed);
        }
    }

    private Task<bool> HasGradesAsync(int id, CancellationToken cancellationToken) =>
        Db.Grades.AnyAsync(g => g.AssessmentId == id, cancellationToken);
}

using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>A subject of a curriculum in one semester, with its hours and control form.</summary>
public class CurriculumItemService(
    AppDbContext db, IValidator<CurriculumItemRequest> validator, ICurrentAccess current, CurriculumScope scope)
    : ResourceService<CurriculumItem, CurriculumItemDto, CurriculumItemQuery, CurriculumItemRequest>(
        db, validator, current)
{
    protected override string ManagePermission => PermissionNames.CurriculaManage;

    protected override Expression<Func<CurriculumItem, CurriculumItemDto>> Projection => i => new CurriculumItemDto(
        i.Id,
        i.CurriculumId,
        i.SubjectId,
        i.Subject.Name,
        i.Semester,
        (i.Semester + 1) / 2,
        i.ControlFormId,
        i.ControlForm.Name,
        i.HasCoursework,
        new CurriculumHours(
            i.LectureHours,
            i.PracticeHours,
            i.SeminarHours,
            i.LabHours,
            i.ConsultationHours,
            i.CreditHours,
            i.ExamHours,
            i.RatingHours,
            i.OtherHours,
            i.SelfStudyHours));

    protected override SortMap<CurriculumItem> Sorting { get; } = new SortMap<CurriculumItem>(defaultSort: "semester")
        .Add("semester", i => i.Semester)
        .Add("subjectName", i => i.Subject.Name);

    protected override IQueryable<CurriculumItem> Limit(IQueryable<CurriculumItem> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var curricula = scope.Limit(Db.Curricula, access);
        return query.Where(i => curricula.Any(c => c.Id == i.CurriculumId));
    }

    protected override IQueryable<CurriculumItem> Filter(
        IQueryable<CurriculumItem> query, CurriculumItemQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(i => i.Subject.Name.Contains(request.Search));
        }

        if (request.CurriculumId is { } curriculumId)
        {
            query = query.Where(i => i.CurriculumId == curriculumId);
        }

        if (request.SubjectId is { } subjectId)
        {
            query = query.Where(i => i.SubjectId == subjectId);
        }

        if (request.Course is { } course)
        {
            query = query.Where(i => (i.Semester + 1) / 2 == course);
        }

        return request.Semester is { } semester ? query.Where(i => i.Semester == semester) : query;
    }

    protected override void Apply(CurriculumItem entity, CurriculumItemRequest request)
    {
        entity.CurriculumId = request.CurriculumId;
        entity.SubjectId = request.SubjectId;
        entity.Semester = request.Semester;
        entity.ControlFormId = request.ControlFormId;
        entity.HasCoursework = request.HasCoursework;
        entity.LectureHours = request.Hours.Lecture;
        entity.PracticeHours = request.Hours.Practice;
        entity.SeminarHours = request.Hours.Seminar;
        entity.LabHours = request.Hours.Lab;
        entity.ConsultationHours = request.Hours.Consultation;
        entity.CreditHours = request.Hours.Credit;
        entity.ExamHours = request.Hours.Exam;
        entity.RatingHours = request.Hours.Rating;
        entity.OtherHours = request.Hours.Other;
        entity.SelfStudyHours = request.Hours.SelfStudy;
    }

    /// <summary>
    /// Once teachers are assigned, the subject stays in its place, and the hours they are assigned to
    /// cannot disappear; their number can still change.
    /// </summary>
    protected override async Task CheckAsync(CurriculumItem entity, CancellationToken cancellationToken)
    {
        if (entity.Id == 0)
        {
            return;
        }

        var assigned = await Db.TeachingAssignments
            .Where(a => a.CurriculumItemId == entity.Id)
            .Select(a => a.LoadType)
            .Distinct()
            .ToListAsync(cancellationToken);
        if (assigned.Count == 0)
        {
            return;
        }

        var entry = Db.Entry(entity);
        var moved = entry.Property(i => i.CurriculumId).IsModified
            || entry.Property(i => i.SubjectId).IsModified
            || entry.Property(i => i.Semester).IsModified;
        var hours = new CurriculumHours(
            entity.LectureHours, entity.PracticeHours, entity.SeminarHours, entity.LabHours,
            entity.ConsultationHours, entity.CreditHours, entity.ExamHours, entity.RatingHours,
            entity.OtherHours, entity.SelfStudyHours);

        if (moved || assigned.Any(type => hours.Of(type) == 0))
        {
            throw AppException.Conflict(ErrorKeys.CurriculumItemInUse);
        }

        await EnsureStatementsStandAsync(entity, cancellationToken);
    }

    /// <summary>Statements take the control form and the coursework from the curriculum.</summary>
    private async Task EnsureStatementsStandAsync(CurriculumItem entity, CancellationToken cancellationToken)
    {
        var formChanged = Db.Entry(entity).Property(i => i.ControlFormId).IsModified;
        var courseworkRemoved = !entity.HasCoursework;

        if (await Db.Assessments.AnyAsync(
            a => a.TeachingAssignment.CurriculumItemId == entity.Id
                && (formChanged && a.Kind == AssessmentKind.Final
                    || courseworkRemoved && a.Kind == AssessmentKind.Coursework),
            cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.CurriculumItemHasStatement);
        }
    }
}

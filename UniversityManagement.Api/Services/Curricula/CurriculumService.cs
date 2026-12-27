using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Curricula;

/// <summary>A curriculum of one intake: specialty, year of admission and form of study.</summary>
public class CurriculumService(
    AppDbContext db, IValidator<CurriculumRequest> validator, ICurrentAccess current, CurriculumScope scope)
    : ResourceService<Curriculum, CurriculumDto, CurriculumQuery, CurriculumRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.CurriculaManage;

    protected override Expression<Func<Curriculum, CurriculumDto>> Projection => c => new CurriculumDto(
        c.Id,
        c.Name,
        c.SpecialtyId,
        c.Specialty.Code,
        c.Specialty.Name,
        c.Specialty.Department.FacultyId,
        c.Specialty.Department.Faculty.Name,
        c.AdmissionYear,
        c.StudyForm);

    protected override SortMap<Curriculum> Sorting { get; } = new SortMap<Curriculum>()
        .Add("name", c => c.Name)
        .Add("specialtyName", c => c.Specialty.Name)
        .Add("admissionYear", c => c.AdmissionYear);

    protected override IQueryable<Curriculum> Limit(IQueryable<Curriculum> query, PermissionAccess access) =>
        scope.Limit(query, access);

    protected override IQueryable<Curriculum> Filter(IQueryable<Curriculum> query, CurriculumQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(c => c.Name.Contains(request.Search)
                || c.Specialty.Name.Contains(request.Search)
                || c.Specialty.Code.Contains(request.Search));
        }

        if (request.FacultyId is { } facultyId)
        {
            query = query.Where(c => c.Specialty.Department.FacultyId == facultyId);
        }

        if (request.SpecialtyId is { } specialtyId)
        {
            query = query.Where(c => c.SpecialtyId == specialtyId);
        }

        if (request.StudyForm is { } studyForm)
        {
            query = query.Where(c => c.StudyForm == studyForm);
        }

        return request.AdmissionYear is { } year ? query.Where(c => c.AdmissionYear == year) : query;
    }

    protected override void Apply(Curriculum entity, CurriculumRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.SpecialtyId = request.SpecialtyId;
        entity.AdmissionYear = request.AdmissionYear;
        entity.StudyForm = request.StudyForm;
    }

    /// <summary>Once teachers are assigned, the curriculum stays with its intake.</summary>
    protected override async Task CheckAsync(Curriculum entity, CancellationToken cancellationToken)
    {
        if (entity.Id == 0)
        {
            return;
        }

        var entry = Db.Entry(entity);
        var moved = entry.Property(c => c.SpecialtyId).IsModified
            || entry.Property(c => c.AdmissionYear).IsModified
            || entry.Property(c => c.StudyForm).IsModified;

        if (moved && await Db.TeachingAssignments.AnyAsync(
            a => a.CurriculumItem.CurriculumId == entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.CurriculumInUse);
        }
    }

    /// <summary>The subjects go together with the curriculum; assigned teachers keep both.</summary>
    protected override async Task RemoveDependentsAsync(Curriculum entity, CancellationToken cancellationToken) =>
        Db.RemoveRange(await Db.CurriculumItems
            .Where(i => i.CurriculumId == entity.Id)
            .ToListAsync(cancellationToken));
}

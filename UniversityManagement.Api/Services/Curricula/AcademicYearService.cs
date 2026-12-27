using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Curricula;

public class AcademicYearService(AppDbContext db, IValidator<AcademicYearRequest> validator, ICurrentAccess current)
    : ResourceService<AcademicYear, AcademicYearDto, PageRequest, AcademicYearRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.DictionariesManage;

    protected override Expression<Func<AcademicYear, AcademicYearDto>> Projection =>
        y => new AcademicYearDto(y.Id, y.Name, y.StartDate, y.EndDate);

    protected override SortMap<AcademicYear> Sorting { get; } = new SortMap<AcademicYear>()
        .Add("name", y => y.Name)
        .Add("startDate", y => y.StartDate);

    protected override IQueryable<AcademicYear> Filter(IQueryable<AcademicYear> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search) ? query : query.Where(y => y.Name.Contains(request.Search));

    protected override void Apply(AcademicYear entity, AcademicYearRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;
    }

    protected override async Task CheckAsync(AcademicYear year, CancellationToken cancellationToken)
    {
        if (await Db.AcademicYears.AnyAsync(
            y => y.Id != year.Id && y.StartDate <= year.EndDate && year.StartDate <= y.EndDate, cancellationToken))
        {
            throw FieldError.For("StartDate", "Учебный год пересекается по датам с другим учебным годом");
        }

        if (await Db.Semesters.AnyAsync(
            s => s.AcademicYearId == year.Id && (s.StartDate < year.StartDate || s.EndDate > year.EndDate),
            cancellationToken))
        {
            throw FieldError.For("StartDate", "Семестры этого года выходят за его новые даты");
        }
    }
}

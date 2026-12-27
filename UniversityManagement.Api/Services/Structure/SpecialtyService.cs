using System.Linq.Expressions;
using FluentValidation;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Structure;

public class SpecialtyService(AppDbContext db, IValidator<SpecialtyRequest> validator, ICurrentAccess current)
    : ResourceService<Specialty, SpecialtyDto, SpecialtyQuery, SpecialtyRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.StructureManage;

    protected override Expression<Func<Specialty, SpecialtyDto>> Projection => s => new SpecialtyDto(
        s.Id,
        s.Code,
        s.Name,
        s.DepartmentId,
        s.Department.Name,
        s.Department.FacultyId,
        s.Department.Faculty.Name);

    protected override SortMap<Specialty> Sorting { get; } = new SortMap<Specialty>()
        .Add("code", s => s.Code)
        .Add("name", s => s.Name)
        .Add("departmentName", s => s.Department.Name)
        .Add("facultyName", s => s.Department.Faculty.Name);

    protected override IQueryable<Specialty> Filter(IQueryable<Specialty> query, SpecialtyQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(s => s.Name.Contains(request.Search) || s.Code.Contains(request.Search));
        }

        if (request.DepartmentId is { } departmentId)
        {
            query = query.Where(s => s.DepartmentId == departmentId);
        }

        return request.FacultyId is { } facultyId
            ? query.Where(s => s.Department.FacultyId == facultyId)
            : query;
    }

    protected override void Apply(Specialty entity, SpecialtyRequest request)
    {
        entity.Code = request.Code.Trim();
        entity.Name = request.Name.Trim();
        entity.DepartmentId = request.DepartmentId;
    }
}

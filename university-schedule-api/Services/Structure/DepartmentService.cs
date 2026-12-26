using System.Linq.Expressions;
using FluentValidation;
using university_schedule_api.Authorization;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Services.Access.Permissions;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Structure;

public class DepartmentService(AppDbContext db, IValidator<DepartmentRequest> validator, ICurrentAccess current)
    : ResourceService<Department, DepartmentDto, DepartmentQuery, DepartmentRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.StructureManage;

    protected override Expression<Func<Department, DepartmentDto>> Projection =>
        d => new DepartmentDto(d.Id, d.Name, d.FacultyId, d.Faculty.Name);

    protected override SortMap<Department> Sorting { get; } = new SortMap<Department>()
        .Add("name", d => d.Name)
        .Add("facultyName", d => d.Faculty.Name);

    protected override IQueryable<Department> Filter(IQueryable<Department> query, DepartmentQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(d => d.Name.Contains(request.Search));
        }

        return request.FacultyId is { } facultyId ? query.Where(d => d.FacultyId == facultyId) : query;
    }

    protected override void Apply(Department entity, DepartmentRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.FacultyId = request.FacultyId;
    }
}

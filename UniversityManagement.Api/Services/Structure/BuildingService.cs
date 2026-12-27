using System.Linq.Expressions;
using FluentValidation;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Structure;

public class BuildingService(AppDbContext db, IValidator<BuildingRequest> validator, ICurrentAccess current)
    : ResourceService<Building, BuildingDto, PageRequest, BuildingRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.StructureManage;

    protected override Expression<Func<Building, BuildingDto>> Projection =>
        b => new BuildingDto(b.Id, b.Name, b.Address);

    protected override SortMap<Building> Sorting { get; } = new SortMap<Building>().Add("name", b => b.Name);

    protected override IQueryable<Building> Filter(IQueryable<Building> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search)
            ? query
            : query.Where(b => b.Name.Contains(request.Search) || b.Address!.Contains(request.Search));

    protected override void Apply(Building entity, BuildingRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.Address = request.Address.TrimToNull();
    }
}

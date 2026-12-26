using System.Linq.Expressions;
using FluentValidation;
using university_schedule_api.Authorization;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Structure;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Extensions;
using university_schedule_api.Services.Access.Permissions;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Structure;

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

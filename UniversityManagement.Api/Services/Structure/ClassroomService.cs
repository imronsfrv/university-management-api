using System.Linq.Expressions;
using FluentValidation;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Extensions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Structure;

public class ClassroomService(AppDbContext db, IValidator<ClassroomRequest> validator, ICurrentAccess current)
    : ResourceService<Classroom, ClassroomDto, ClassroomQuery, ClassroomRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.StructureManage;

    protected override Expression<Func<Classroom, ClassroomDto>> Projection => c => new ClassroomDto(
        c.Id,
        c.Number,
        c.Name,
        c.BuildingId,
        c.Building.Name,
        c.ClassroomTypeId,
        c.ClassroomType.Name,
        c.Floor,
        c.Capacity,
        c.Equipment);

    protected override SortMap<Classroom> Sorting { get; } = new SortMap<Classroom>()
        .Add("number", c => c.Number)
        .Add("name", c => c.Name)
        .Add("capacity", c => c.Capacity)
        .Add("buildingName", c => c.Building.Name);

    protected override IQueryable<Classroom> Filter(IQueryable<Classroom> query, ClassroomQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var number = int.TryParse(request.Search, out var parsed) ? parsed : (int?)null;
            query = query.Where(c => c.Number == number
                || c.Name!.Contains(request.Search)
                || c.Equipment!.Contains(request.Search));
        }

        if (request.BuildingId is { } buildingId)
        {
            query = query.Where(c => c.BuildingId == buildingId);
        }

        if (request.ClassroomTypeId is { } typeId)
        {
            query = query.Where(c => c.ClassroomTypeId == typeId);
        }

        if (request.Floor is { } floor)
        {
            query = query.Where(c => c.Floor == floor);
        }

        return request.MinCapacity is { } capacity ? query.Where(c => c.Capacity >= capacity) : query;
    }

    protected override void Apply(Classroom entity, ClassroomRequest request)
    {
        entity.Number = request.Number;
        entity.Name = request.Name.TrimToNull();
        entity.BuildingId = request.BuildingId;
        entity.ClassroomTypeId = request.ClassroomTypeId;
        entity.Floor = request.Floor;
        entity.Capacity = request.Capacity;
        entity.Equipment = request.Equipment.TrimToNull();
    }
}

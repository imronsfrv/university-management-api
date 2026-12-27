using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Validators.Common;

namespace UniversityManagement.Api.Services.Schedule;

public class BellService(AppDbContext db, IValidator<BellRequest> validator, ICurrentAccess current)
    : ResourceService<Bell, BellDto, PageRequest, BellRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.ScheduleManage;

    protected override Expression<Func<Bell, BellDto>> Projection =>
        b => new BellDto(b.Id, b.PairNumber, b.StartTime, b.EndTime);

    protected override SortMap<Bell> Sorting { get; } = new SortMap<Bell>(defaultSort: "pairNumber")
        .Add("pairNumber", b => b.PairNumber);

    protected override void Apply(Bell entity, BellRequest request)
    {
        entity.PairNumber = request.PairNumber;
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;
    }

    /// <summary>The periods follow each other in the order of their numbers.</summary>
    protected override async Task CheckAsync(Bell bell, CancellationToken cancellationToken)
    {
        if (await Db.Bells.AnyAsync(
            b => b.Id != bell.Id
                && (b.PairNumber < bell.PairNumber && b.EndTime > bell.StartTime
                    || b.PairNumber > bell.PairNumber && b.StartTime < bell.EndTime),
            cancellationToken))
        {
            throw FieldError.For("StartTime", "Время пересекается с другой парой или нарушает порядок пар");
        }
    }
}

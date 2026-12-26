using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Authorization;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Dictionaries;
using university_schedule_api.Entities.Dictionaries;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;
using university_schedule_api.Services.Access.Permissions;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Dictionaries;

public class ControlFormService(AppDbContext db, IValidator<ControlFormRequest> validator, ICurrentAccess current)
    : ResourceService<ControlForm, ControlFormDto, PageRequest, ControlFormRequest>(db, validator, current)
{
    protected override string ManagePermission => PermissionNames.DictionariesManage;

    protected override Expression<Func<ControlForm, ControlFormDto>> Projection =>
        f => new ControlFormDto(f.Id, f.Name, f.IsPassFail);

    protected override SortMap<ControlForm> Sorting { get; } = new SortMap<ControlForm>().Add("name", f => f.Name);

    protected override IQueryable<ControlForm> Filter(IQueryable<ControlForm> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search) ? query : query.Where(f => f.Name.Contains(request.Search));

    protected override void Apply(ControlForm entity, ControlFormRequest request)
    {
        entity.Name = request.Name.Trim();
        entity.IsPassFail = request.IsPassFail;
    }

    /// <summary>The kind of result cannot change once curricula or assessments rely on it.</summary>
    protected override async Task CheckAsync(ControlForm entity, CancellationToken cancellationToken)
    {
        if (entity.Id == 0 || Equals(Db.Entry(entity).OriginalValues[nameof(ControlForm.IsPassFail)], entity.IsPassFail))
        {
            return;
        }

        if (await Db.CurriculumItems.AnyAsync(i => i.ControlFormId == entity.Id, cancellationToken)
            || await Db.Assessments.AnyAsync(a => a.ControlFormId == entity.Id, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.ControlFormInUse);
        }
    }
}

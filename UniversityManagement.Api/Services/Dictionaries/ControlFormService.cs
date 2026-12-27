using System.Linq.Expressions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Dictionaries;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Dictionaries;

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

using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Common;

/// <summary>
/// CRUD that knows the permission of changes: it marks the records the caller may edit and limits
/// the records to the ones the permission of the called endpoint covers.
/// </summary>
public abstract class ResourceService<TEntity, TDto, TQuery, TRequest>(
    AppDbContext db, IValidator<TRequest> validator, ICurrentAccess current)
    : CrudService<TEntity, TDto, TQuery, TRequest>(db, validator)
    where TEntity : BaseEntity, new()
    where TDto : ResourceDto
    where TQuery : PageRequest
{
    protected abstract string ManagePermission { get; }

    /// <summary>The rights of the caller.</summary>
    protected ICurrentAccess Access { get; } = current;

    /// <summary>
    /// The records one permission covers. Override for a resource that can be limited to a faculty
    /// or to "own" records; otherwise only the whole of it can be given.
    /// </summary>
    protected virtual IQueryable<TEntity> Limit(IQueryable<TEntity> query, PermissionAccess access) =>
        access.All ? query : query.Where(_ => false);

    protected sealed override IQueryable<TEntity> Scope(IQueryable<TEntity> query) =>
        Access.Granted is { } access ? Limit(query, access) : query;

    protected override async Task<IReadOnlyList<TDto>> CompleteAsync(
        IReadOnlyList<TDto> items, CancellationToken cancellationToken)
    {
        var editable = await EditableAsync(items.Select(i => i.Id).ToList(), cancellationToken);
        return items.Select(i => editable.Contains(i.Id) ? i with { Actions = RecordActionsDto.Full } : i).ToList();
    }

    private async Task<IReadOnlySet<int>> EditableAsync(List<int> ids, CancellationToken cancellationToken)
    {
        var access = Access.User?.Find(ManagePermission);
        if (access is null)
        {
            return new HashSet<int>();
        }

        if (access.All)
        {
            return ids.ToHashSet();
        }

        var editable = await Limit(Db.Set<TEntity>(), access)
            .Where(e => ids.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);
        return editable.ToHashSet();
    }
}

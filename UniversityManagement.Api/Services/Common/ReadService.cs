using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Extensions;

namespace UniversityManagement.Api.Services.Common;

/// <summary>List with pagination and reading by id. A service only says how to show, filter and sort.</summary>
public abstract class ReadService<TEntity, TDto, TQuery>(AppDbContext db) : IReadService<TDto, TQuery>
    where TEntity : BaseEntity
    where TDto : class
    where TQuery : PageRequest
{
    protected AppDbContext Db { get; } = db;

    /// <summary>Entity to DTO; the database reads only the columns used here.</summary>
    protected abstract Expression<Func<TEntity, TDto>> Projection { get; }

    protected virtual SortMap<TEntity> Sorting { get; } = new();

    /// <summary>
    /// The records the current user may work with at all. Everything goes through it,
    /// so a record outside of it looks as if it does not exist.
    /// </summary>
    protected virtual IQueryable<TEntity> Scope(IQueryable<TEntity> query) => query;

    /// <summary>Search and filters of the list.</summary>
    protected virtual IQueryable<TEntity> Filter(IQueryable<TEntity> query, TQuery request) => query;

    /// <summary>Fills in what the database cannot, such as the actions allowed for each record.</summary>
    protected virtual Task<IReadOnlyList<TDto>> CompleteAsync(
        IReadOnlyList<TDto> items, CancellationToken cancellationToken) => Task.FromResult(items);

    /// <summary>What only a single record comes with, not the ones in a list.</summary>
    protected virtual Task<TDto> CompleteDetailsAsync(TDto item, CancellationToken cancellationToken) =>
        Task.FromResult(item);

    public async Task<PagedResult<TDto>> GetPageAsync(TQuery request, CancellationToken cancellationToken)
    {
        var page = await Sorting.Apply(Filter(Scope(Db.Set<TEntity>().AsNoTracking()), request), request)
            .ToPagedResultAsync(request, Projection, cancellationToken);

        return page with { Items = await CompleteAsync(page.Items, cancellationToken) };
    }

    public async Task<TDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var item = await Scope(Db.Set<TEntity>().AsNoTracking())
            .Where(e => e.Id == id)
            .Select(Projection)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.NotFound();

        var completed = (await CompleteAsync([item], cancellationToken))[0];
        return await CompleteDetailsAsync(completed, cancellationToken);
    }
}

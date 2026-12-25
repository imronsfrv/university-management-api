using System.Linq.Expressions;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Common;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;

namespace university_schedule_api.Services.Common;

/// <summary>The fields a list may be sorted by; nothing else from the request reaches the query.</summary>
public class SortMap<TEntity> where TEntity : class, IEntity
{
    private readonly Dictionary<string, Func<IQueryable<TEntity>, bool, IOrderedQueryable<TEntity>>> _fields =
        new(StringComparer.OrdinalIgnoreCase);

    public SortMap() => Add("id", e => e.Id);

    public SortMap<TEntity> Add<TKey>(string name, Expression<Func<TEntity, TKey>> field)
    {
        _fields[name] = (query, descending) => descending ? query.OrderByDescending(field) : query.OrderBy(field);
        return this;
    }

    public IOrderedQueryable<TEntity> Apply(IQueryable<TEntity> query, PageRequest request)
    {
        var name = string.IsNullOrWhiteSpace(request.SortBy) ? "id" : request.SortBy;
        if (!_fields.TryGetValue(name, out var order))
        {
            throw AppException.BadRequest(ErrorKeys.InvalidSort);
        }

        // The id breaks ties, so that pages stay stable.
        return order(query, request.Descending).ThenBy(e => e.Id);
    }
}

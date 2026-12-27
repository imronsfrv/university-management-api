using System.Linq.Expressions;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;

namespace UniversityManagement.Api.Services.Common;

/// <summary>The fields a list may be sorted by; nothing else from the request reaches the query.</summary>
public class SortMap<TEntity> where TEntity : class, IEntity
{
    private readonly Dictionary<string, Func<IQueryable<TEntity>, bool, IOrderedQueryable<TEntity>>> _fields =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly string _defaultSort;
    private readonly bool _defaultDescending;

    /// <summary>The default applies when the request does not name a field.</summary>
    public SortMap(string defaultSort = "id", bool defaultDescending = false)
    {
        _defaultSort = defaultSort;
        _defaultDescending = defaultDescending;
        Add("id", e => e.Id);
    }

    public SortMap<TEntity> Add<TKey>(string name, Expression<Func<TEntity, TKey>> field)
    {
        _fields[name] = (query, descending) => descending ? query.OrderByDescending(field) : query.OrderBy(field);
        return this;
    }

    /// <summary>A sort by two fields, such as the date and then the pair.</summary>
    public SortMap<TEntity> Add<TKey, TThen>(
        string name, Expression<Func<TEntity, TKey>> field, Expression<Func<TEntity, TThen>> then)
    {
        _fields[name] = (query, descending) => descending
            ? query.OrderByDescending(field).ThenByDescending(then)
            : query.OrderBy(field).ThenBy(then);
        return this;
    }

    public IOrderedQueryable<TEntity> Apply(IQueryable<TEntity> query, PageRequest request)
    {
        var byDefault = string.IsNullOrWhiteSpace(request.SortBy);
        var name = byDefault ? _defaultSort : request.SortBy!;
        if (!_fields.TryGetValue(name, out var order))
        {
            throw AppException.BadRequest(ErrorKeys.InvalidSort);
        }

        var descending = request.Descending || byDefault && _defaultDescending;
        var ordered = order(query, descending);

        // The id breaks ties, so that pages stay stable.
        return descending ? ordered.ThenByDescending(e => e.Id) : ordered.ThenBy(e => e.Id);
    }
}

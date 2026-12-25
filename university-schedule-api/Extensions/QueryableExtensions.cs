using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Errors;
using university_schedule_api.Exceptions;

namespace university_schedule_api.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Counts and reads one page in the database. It takes only an ordered query,
    /// because without an order the same record can show up on two pages.
    /// </summary>
    public static async Task<PagedResult<TDto>> ToPagedResultAsync<TEntity, TDto>(
        this IOrderedQueryable<TEntity> query,
        PageRequest request,
        Expression<Func<TEntity, TDto>> projection,
        CancellationToken cancellationToken)
    {
        if (request.Page < 1)
        {
            throw AppException.BadRequest(ErrorKeys.InvalidPage);
        }

        if (request.PageSize is < 1 or > PageRequest.MaxPageSize)
        {
            throw AppException.BadRequest(ErrorKeys.InvalidPageSize);
        }

        var total = await query.CountAsync(cancellationToken);
        var skip = (long)(request.Page - 1) * request.PageSize;
        List<TDto> items = skip < total
            ? await query.Skip((int)skip).Take(request.PageSize).Select(projection).ToListAsync(cancellationToken)
            : [];

        return new PagedResult<TDto>(items, request.Page, request.PageSize, total);
    }
}

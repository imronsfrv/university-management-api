using FluentValidation;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Common;
using university_schedule_api.Exceptions;

namespace university_schedule_api.Services.Common;

/// <summary>Adds creating, changing and deleting to <see cref="ReadService{TEntity,TDto,TQuery}"/>.</summary>
public abstract class CrudService<TEntity, TDto, TQuery, TRequest>(AppDbContext db, IValidator<TRequest> validator)
    : ReadService<TEntity, TDto, TQuery>(db), ICrudService<TDto, TQuery, TRequest>
    where TEntity : BaseEntity, new()
    where TDto : class
    where TQuery : PageRequest
{
    /// <summary>Copies the request into a new or existing entity.</summary>
    protected abstract void Apply(TEntity entity, TRequest request);

    public async Task<TDto> CreateAsync(TRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = new TEntity();
        Apply(entity, request);
        Db.Add(entity);
        await Db.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<TDto> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = await LoadAsync(id, cancellationToken);
        Apply(entity, request);
        await Db.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        Db.Remove(await LoadAsync(id, cancellationToken));
        await Db.SaveChangesAsync(cancellationToken);
    }

    private async Task<TEntity> LoadAsync(int id, CancellationToken cancellationToken) =>
        await Scope(Db.Set<TEntity>()).FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
        ?? throw AppException.NotFound();
}

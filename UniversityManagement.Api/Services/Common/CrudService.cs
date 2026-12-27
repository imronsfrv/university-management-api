using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Exceptions;

namespace UniversityManagement.Api.Services.Common;

/// <summary>Adds creating, changing and deleting to <see cref="ReadService{TEntity,TDto,TQuery}"/>.</summary>
public abstract class CrudService<TEntity, TDto, TQuery, TRequest>(AppDbContext db, IValidator<TRequest> validator)
    : ReadService<TEntity, TDto, TQuery>(db), ICrudService<TDto, TQuery, TRequest>
    where TEntity : BaseEntity, new()
    where TDto : class
    where TQuery : PageRequest
{
    /// <summary>Copies the request into a new or existing entity.</summary>
    protected abstract void Apply(TEntity entity, TRequest request);

    /// <summary>
    /// Rules that need other records; runs after <see cref="Apply"/>, before saving, in the same
    /// transaction as the save.
    /// </summary>
    protected virtual Task CheckAsync(TEntity entity, CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>What is removed together with the record, in the same save.</summary>
    protected virtual Task RemoveDependentsAsync(TEntity entity, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public async Task<TDto> CreateAsync(TRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var entity = new TEntity();
        await using (var transaction = await Db.Database.BeginTransactionAsync(cancellationToken))
        {
            Apply(entity, request);
            await CheckAsync(entity, cancellationToken);
            Db.Add(entity);
            await SaveInScopeAsync(entity, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<TDto> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        await using (var transaction = await Db.Database.BeginTransactionAsync(cancellationToken))
        {
            var entity = await LoadAsync(id, cancellationToken);
            Apply(entity, request);
            await CheckAsync(entity, cancellationToken);
            await SaveInScopeAsync(entity, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaction = await Db.Database.BeginTransactionAsync(cancellationToken);
        var entity = await LoadAsync(id, cancellationToken);
        await RemoveDependentsAsync(entity, cancellationToken);
        Db.Remove(entity);
        await Db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>
    /// Saves only if the record ends up inside <c>Scope</c>: nobody may create a record for another
    /// faculty, or move one there. The caller rolls the save back otherwise.
    /// </summary>
    private async Task SaveInScopeAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await Db.SaveChangesAsync(cancellationToken);
        if (!await Scope(Db.Set<TEntity>()).AnyAsync(e => e.Id == entity.Id, cancellationToken))
        {
            throw AppException.Forbidden();
        }
    }

    private async Task<TEntity> LoadAsync(int id, CancellationToken cancellationToken) =>
        await Scope(Db.Set<TEntity>()).FirstOrDefaultAsync(e => e.Id == id, cancellationToken)
        ?? throw AppException.NotFound();
}

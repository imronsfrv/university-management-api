using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Common;
using university_schedule_api.Services.Access.Permissions;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Services.Common;

/// <summary>CRUD of a table that has nothing but a name.</summary>
public abstract class NamedItemService<TEntity>(AppDbContext db, ICurrentAccess current)
    : ResourceService<TEntity, NamedItemDto, PageRequest, NamedItemRequest>(
        db, new NamedItemRequestValidator<TEntity>(NameLength(db)), current)
    where TEntity : NamedEntity, new()
{
    protected override Expression<Func<TEntity, NamedItemDto>> Projection => e => new NamedItemDto(e.Id, e.Name);

    protected override SortMap<TEntity> Sorting { get; } = new SortMap<TEntity>().Add("name", e => e.Name);

    protected override IQueryable<TEntity> Filter(IQueryable<TEntity> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search) ? query : query.Where(e => e.Name.Contains(request.Search));

    protected override void Apply(TEntity entity, NamedItemRequest request) => entity.Name = request.Name.Trim();

    // The column length is already in the model; the validator must not repeat it.
    private static int NameLength(AppDbContext db) =>
        db.Model.FindEntityType(typeof(TEntity))!.FindProperty(nameof(NamedEntity.Name))!.GetMaxLength()!.Value;
}

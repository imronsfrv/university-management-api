using System.Linq.Expressions;
using university_schedule_api.Authorization;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Access;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Access;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Access.Permissions;

/// <summary>The list of permissions, for choosing personal rights.</summary>
public class PermissionService(AppDbContext db) : ReadService<Permission, PermissionDto, PageRequest>(db)
{
    protected override Expression<Func<Permission, PermissionDto>> Projection =>
        p => new PermissionDto(p.Id, p.Name, p.Description);

    protected override SortMap<Permission> Sorting { get; } = new SortMap<Permission>().Add("name", p => p.Name);

    protected override IQueryable<Permission> Filter(IQueryable<Permission> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search)
            ? query
            : query.Where(p => p.Name.Contains(request.Search) || p.Description.Contains(request.Search));

    protected override Task<IReadOnlyList<PermissionDto>> CompleteAsync(
        IReadOnlyList<PermissionDto> items, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PermissionDto>>(
            items.Select(p => p with { AllowedScopes = PermissionNames.ScopesOf(p.Name) }).ToList());
}

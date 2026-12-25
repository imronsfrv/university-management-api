using System.Linq.Expressions;
using university_schedule_api.Data;
using university_schedule_api.DTOs.Access;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Entities.Access;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Services.Access.Roles;

/// <summary>The roles are fixed by the database scripts; the API only shows and assigns them.</summary>
public class RoleService(AppDbContext db) : ReadService<Role, RoleDto, PageRequest>(db)
{
    protected override Expression<Func<Role, RoleDto>> Projection => r => new RoleDto(
        r.Id,
        r.Name,
        r.Title,
        r.RequiresFaculty,
        r.RolePermissions
            .OrderBy(p => p.Permission.Name)
            .Select(p => new RolePermissionDto(p.Permission.Name, p.Permission.Description, p.Scope))
            .ToList());

    protected override SortMap<Role> Sorting { get; } = new SortMap<Role>().Add("title", r => r.Title);

    protected override IQueryable<Role> Filter(IQueryable<Role> query, PageRequest request) =>
        string.IsNullOrWhiteSpace(request.Search) ? query : query.Where(r => r.Title.Contains(request.Search));
}

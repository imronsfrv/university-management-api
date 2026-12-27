using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Services.Access.Roles;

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

    /// <summary>SuperAdmin has no rows in РолиРазрешения, yet the list must show what it gives.</summary>
    protected override async Task<IReadOnlyList<RoleDto>> CompleteAsync(
        IReadOnlyList<RoleDto> items, CancellationToken cancellationToken)
    {
        if (items.All(r => r.Name != RoleNames.SuperAdmin))
        {
            return items;
        }

        var all = await Db.Permissions.AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new RolePermissionDto(p.Name, p.Description, PermissionScope.All))
            .ToListAsync(cancellationToken);
        return items.Select(r => r.Name == RoleNames.SuperAdmin ? r with { Permissions = all } : r).ToList();
    }
}

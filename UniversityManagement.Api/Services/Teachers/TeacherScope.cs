using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Teachers;

/// <summary>
/// Which teachers a permission covers. A faculty permission covers those of its departments;
/// "own" covers the user's own record.
/// </summary>
public class TeacherScope(AppDbContext db, ICurrentAccess current)
{
    /// <summary>The teachers covered by the permission of the called endpoint.</summary>
    public IQueryable<Teacher> Granted => Limit(db.Teachers, current.Granted!);

    public IQueryable<Teacher> Limit(IQueryable<Teacher> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var users = db.Users;
        return query.Where(t =>
            faculties.Contains(t.Department.FacultyId)
            || own && users.Any(u => u.Id == userId && u.TeacherId == t.Id));
    }

    /// <summary>A teacher to work with; one that is not covered looks as if it does not exist.</summary>
    public async Task<Teacher> LoadAsync(int id, CancellationToken cancellationToken) =>
        await Granted.FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
        ?? throw AppException.NotFound();

    /// <summary>Whether the account of the caller belongs to this teacher.</summary>
    public async Task<bool> IsSelfAsync(int id, CancellationToken cancellationToken)
    {
        var userId = current.User!.UserId;
        return await db.Users.AnyAsync(u => u.Id == userId && u.TeacherId == id, cancellationToken);
    }

    /// <summary>Which of the teachers one permission of the caller covers.</summary>
    public async Task<IReadOnlySet<int>> CoveredAsync(
        string permission, IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        var access = current.User?.Find(permission);
        if (access is null)
        {
            return new HashSet<int>();
        }

        if (access.All)
        {
            return ids.ToHashSet();
        }

        var covered = await Limit(db.Teachers, access)
            .Where(t => ids.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync(cancellationToken);
        return covered.ToHashSet();
    }
}

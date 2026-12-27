using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Students;

/// <summary>
/// Which students a permission covers. A faculty permission covers those whose current (or last)
/// group belongs to the faculty; "own" covers the user's own record.
/// </summary>
public class StudentScope(AppDbContext db, ICurrentAccess current)
{
    /// <summary>The students covered by the permission of the called endpoint.</summary>
    public IQueryable<Student> Granted => Limit(db.Students, current.Granted!);

    /// <param name="query">All the students to choose from.</param>
    /// <param name="access">What one permission covers.</param>
    /// <param name="withTaught">
    /// Makes "own" include the students a teacher teaches. Only for the short card: it must not open
    /// anything personal.
    /// </param>
    public IQueryable<Student> Limit(IQueryable<Student> query, PermissionAccess access, bool withTaught = false)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var users = db.Users;
        return query.Where(s =>
            s.Enrollments.OrderByDescending(e => e.Id).Take(1)
                .Any(e => faculties.Contains(e.Group.Specialty.Department.FacultyId))
            || own && users.Any(u => u.Id == userId
                && (u.StudentId == s.Id
                    || withTaught && s.Enrollments.Any(e => e.ExpelledOn == null
                        && (e.Group.TeachingAssignments.Any(a => a.TeacherId == u.TeacherId)
                            || e.Group.ScheduleEntries.Any(x => x.TeacherId == u.TeacherId))))));
    }

    /// <summary>A student to change; one that is not covered looks as if it does not exist.</summary>
    public async Task<Student> LoadAsync(int id, CancellationToken cancellationToken) =>
        await Granted.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
        ?? throw AppException.NotFound();

    /// <summary>Which of the students one permission of the caller covers.</summary>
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

        var covered = await Limit(db.Students, access)
            .Where(s => ids.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);
        return covered.ToHashSet();
    }

    /// <summary>Nobody puts a student into a group of a faculty they do not manage.</summary>
    public async Task EnsureGroupAllowedAsync(int groupId, CancellationToken cancellationToken)
    {
        var facultyId = await db.Groups
            .Where(g => g.Id == groupId)
            .Select(g => (int?)g.Specialty.Department.FacultyId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.BadRequest(ErrorKeys.RelatedNotFound);

        var access = current.Granted!;
        if (!access.All && !access.FacultyIds.Contains(facultyId))
        {
            throw AppException.Forbidden(ErrorKeys.OtherFaculty);
        }
    }
}

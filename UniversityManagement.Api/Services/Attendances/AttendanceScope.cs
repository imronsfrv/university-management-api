using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Attendances;

/// <summary>
/// Which marks and journals a permission covers. A faculty permission covers the pairs of the
/// faculty's groups; "own" covers the pairs a teacher gave and the marks of a student themselves.
/// </summary>
public class AttendanceScope(AppDbContext db, ICurrentAccess current)
{
    /// <param name="query">All the marks to choose from.</param>
    /// <param name="access">What one permission covers.</param>
    /// <param name="withOwnMarks">
    /// Makes "own" include the marks of the user as a student. Not for the figures of a group: they
    /// would be those of one student.
    /// </param>
    public IQueryable<Attendance> Limit(
        IQueryable<Attendance> query, PermissionAccess access, bool withOwnMarks = true)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var users = db.Users;
        return query.Where(a =>
            faculties.Contains(a.Lesson.ScheduleEntry.Group.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId
                && (u.TeacherId == a.Lesson.TeacherId || withOwnMarks && u.StudentId == a.StudentId)));
    }

    /// <summary>The pairs whose whole list of students may be seen: never that of a student.</summary>
    public IQueryable<Lesson> Journals(IQueryable<Lesson> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var users = db.Users;
        return query.Where(l =>
            faculties.Contains(l.ScheduleEntry.Group.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId && u.TeacherId == l.TeacherId));
    }
}

using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>
/// Which assessments and results a permission covers. A faculty permission covers the faculty's
/// groups; "own" covers the classes of a teacher and the results of a student themselves. An exam, a
/// credit or a coursework belongs to everyone who teaches the subject to the group.
/// </summary>
public class AssessmentScope(AppDbContext db, ICurrentAccess current)
{
    /// <summary>The assessments whose whole list of students may be seen: never those of a student.</summary>
    public IQueryable<Assessment> Limit(IQueryable<Assessment> query, PermissionAccess access)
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
            faculties.Contains(a.TeachingAssignment.Group.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId
                && (u.TeacherId == a.TeachingAssignment.TeacherId
                    || AssessmentKinds.WithStatement.Contains(a.Kind)
                        && a.TeachingAssignment.CurriculumItem.TeachingAssignments.Any(t =>
                            t.GroupId == a.TeachingAssignment.GroupId && t.TeacherId == u.TeacherId))));
    }

    /// <param name="query">All the results to choose from.</param>
    /// <param name="access">What one permission covers.</param>
    /// <param name="wholeGroups">
    /// Leaves out what is covered only because of the student: their own results, and those a dean
    /// sees of a student who came from another faculty. The figures of a group need this: they would
    /// be those of one student.
    /// </param>
    public IQueryable<Grade> Limit(IQueryable<Grade> query, PermissionAccess access, bool wholeGroups = false)
    {
        if (access.All)
        {
            return query;
        }

        var assessments = Limit(db.Assessments, access);
        if (wholeGroups)
        {
            return query.Where(g => assessments.Any(a => a.Id == g.AssessmentId));
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var users = db.Users;
        return query.Where(g =>
            assessments.Any(a => a.Id == g.AssessmentId)
            || g.Student.Enrollments.OrderByDescending(e => e.Id).Take(1)
                .Any(e => faculties.Contains(e.Group.Specialty.Department.FacultyId))
            || own && users.Any(u => u.Id == userId && u.StudentId == g.StudentId));
    }

    /// <summary>An assessment to work with; one that is not covered looks as if it does not exist.</summary>
    public async Task<Assessment> LoadAsync(int id, CancellationToken cancellationToken) =>
        await Limit(db.Assessments, current.Granted!)
            .Include(a => a.ControlForm)
            .Include(a => a.TeachingAssignment.CurriculumItem)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
        ?? throw AppException.NotFound();
}

using university_schedule_api.Data;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Services.Access.Permissions;

namespace university_schedule_api.Services.Curricula;

/// <summary>
/// Which curricula a permission covers. A faculty permission covers those of its specialties;
/// "own" covers the curriculum of the student's current group and those a teacher works by.
/// </summary>
public class CurriculumScope(AppDbContext db, ICurrentAccess current)
{
    public IQueryable<Curriculum> Limit(IQueryable<Curriculum> query, PermissionAccess access)
    {
        if (access.All)
        {
            return query;
        }

        var faculties = access.FacultyIds;
        var own = access.Own;
        var userId = current.User!.UserId;
        var users = db.Users;
        return query.Where(c =>
            faculties.Contains(c.Specialty.Department.FacultyId)
            || own && users.Any(u => u.Id == userId
                && (c.Specialty.Groups.Any(g => g.AdmissionYear == c.AdmissionYear
                        && g.StudyForm == c.StudyForm
                        && g.Enrollments.Any(e => e.StudentId == u.StudentId && e.ExpelledOn == null))
                    || c.CurriculumItems.Any(i => i.TeachingAssignments.Any(a => a.TeacherId == u.TeacherId)))));
    }
}

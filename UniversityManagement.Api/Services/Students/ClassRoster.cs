using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Students;

/// <summary>Who studies in a group on a date: those in it and not on academic leave.</summary>
public class ClassRoster(AppDbContext db)
{
    public IQueryable<Student> Group(int groupId, DateOnly date) => db.Students.Where(s =>
        s.Enrollments.Any(e => e.GroupId == groupId
            && e.EnrolledOn <= date
            && (e.ExpelledOn == null || e.ExpelledOn > date))
        // A transfer keeps the leave, so the last order of another kind tells.
        && !s.Movements
            .Where(m => m.Date <= date && m.Type != StudentMovementType.Transferred)
            .OrderByDescending(m => m.Date)
            .ThenByDescending(m => m.Id)
            .Take(1)
            .Any(m => m.Type == StudentMovementType.AcademicLeave));

    /// <summary>
    /// Those of the group who attend the classes of the assignment: the students of its subgroup, or
    /// the whole group while nobody has been put into it.
    /// </summary>
    public IQueryable<Student> Classes(int assignmentId, int groupId, DateOnly date)
    {
        var listed = db.SubgroupStudents.Where(x => x.TeachingAssignmentId == assignmentId);
        return Group(groupId, date).Where(s => !listed.Any() || listed.Any(x => x.StudentId == s.Id));
    }
}

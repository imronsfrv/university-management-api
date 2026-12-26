using university_schedule_api.Data;
using university_schedule_api.Entities.Schedule;
using university_schedule_api.Entities.Students;
using university_schedule_api.Enums;

namespace university_schedule_api.Services.Attendances;

/// <summary>
/// Who is on the list of a pair: those who were in the group on its date and not on academic leave,
/// and anyone already marked. A pair of a subgroup lists only the students of the subgroup, or the
/// whole group while nobody has been put into it.
/// </summary>
public class AttendanceRoster(AppDbContext db)
{
    /// <param name="lesson">The pair, with its row of the schedule.</param>
    public IQueryable<Student> Of(Lesson lesson)
    {
        var lessonId = lesson.Id;
        var groupId = lesson.ScheduleEntry.GroupId;
        var date = lesson.ScheduleEntry.Date;
        var assignmentId = lesson.ScheduleEntry.TeachingAssignmentId;
        var listed = db.SubgroupStudents.Where(x => x.TeachingAssignmentId == assignmentId);
        return db.Students.Where(s =>
            s.Enrollments.Any(e => e.GroupId == groupId
                && e.EnrolledOn <= date
                && (e.ExpelledOn == null || e.ExpelledOn > date))
            // A transfer keeps the leave, so the last order of another kind tells.
            && !s.Movements
                .Where(m => m.Date <= date && m.Type != StudentMovementType.Transferred)
                .OrderByDescending(m => m.Date)
                .ThenByDescending(m => m.Id)
                .Take(1)
                .Any(m => m.Type == StudentMovementType.AcademicLeave)
            && (!listed.Any() || listed.Any(x => x.StudentId == s.Id))
            || s.Attendances.Any(a => a.LessonId == lessonId));
    }
}

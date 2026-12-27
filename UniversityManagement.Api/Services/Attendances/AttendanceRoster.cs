using UniversityManagement.Api.Data;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Services.Attendances;

/// <summary>
/// Who is on the list of a pair: those who attend its classes on that date, and anyone already marked.
/// </summary>
public class AttendanceRoster(AppDbContext db, ClassRoster classes)
{
    /// <param name="lesson">The pair, with its row of the schedule.</param>
    public IQueryable<Student> Of(Lesson lesson)
    {
        var lessonId = lesson.Id;
        var entry = lesson.ScheduleEntry;
        var attending = classes.Classes(entry.TeachingAssignmentId, entry.GroupId, entry.Date);
        return db.Students.Where(s =>
            attending.Any(x => x.Id == s.Id) || s.Attendances.Any(a => a.LessonId == lessonId));
    }
}

using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;
using university_schedule_api.Enums;

namespace university_schedule_api.Entities.Schedule;

public class Attendance : BaseEntity
{
    public int LessonId { get; set; }
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Reason { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

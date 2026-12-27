using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Schedule;

public class Attendance : BaseEntity
{
    public int LessonId { get; set; }
    public int StudentId { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Reason { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

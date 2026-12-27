using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Schedule;

public class Lesson : BaseEntity
{
    public int ScheduleEntryId { get; set; }
    public int TeacherId { get; set; }
    public string? Topic { get; set; }

    public Teacher Teacher { get; set; } = null!;
    public ScheduleEntry ScheduleEntry { get; set; } = null!;
    public ICollection<Attendance> Attendances { get; } = [];
}

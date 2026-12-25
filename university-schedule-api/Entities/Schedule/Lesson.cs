using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Schedule;

public class Lesson
{
    public int Id { get; set; }
    public int ScheduleEntryId { get; set; }
    public int TeacherId { get; set; }
    public string? Topic { get; set; }

    public Teacher Teacher { get; set; } = null!;
    public ScheduleEntry ScheduleEntry { get; set; } = null!;
    public ICollection<Attendance> Attendances { get; } = [];
}

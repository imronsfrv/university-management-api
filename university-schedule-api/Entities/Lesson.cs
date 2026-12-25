namespace university_schedule_api.Entities;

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

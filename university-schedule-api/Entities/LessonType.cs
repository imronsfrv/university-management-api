namespace university_schedule_api.Entities;

public class LessonType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

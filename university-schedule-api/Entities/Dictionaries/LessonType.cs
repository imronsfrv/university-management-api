using university_schedule_api.Entities.Schedule;

namespace university_schedule_api.Entities.Dictionaries;

public class LessonType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

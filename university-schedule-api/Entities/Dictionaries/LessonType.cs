using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Schedule;

namespace university_schedule_api.Entities.Dictionaries;

public class LessonType : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

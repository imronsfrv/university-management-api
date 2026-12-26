using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Schedule;

namespace university_schedule_api.Entities.Dictionaries;

public class LessonType : NamedEntity
{
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

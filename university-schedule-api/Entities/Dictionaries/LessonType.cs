using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Schedule;
using university_schedule_api.Enums;

namespace university_schedule_api.Entities.Dictionaries;

public class LessonType : NamedEntity
{
    /// <summary>The hours this type is for; without it the type does not go into the schedule.</summary>
    public LoadType? LoadType { get; set; }

    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

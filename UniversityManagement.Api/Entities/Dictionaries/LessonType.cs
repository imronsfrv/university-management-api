using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Dictionaries;

public class LessonType : NamedEntity
{
    /// <summary>The hours this type is for; without it the type does not go into the schedule.</summary>
    public LoadType? LoadType { get; set; }

    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

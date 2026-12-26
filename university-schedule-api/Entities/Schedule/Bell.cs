using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Schedule;

/// <summary>When one class period starts and ends.</summary>
public class Bell : BaseEntity
{
    public byte PairNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}

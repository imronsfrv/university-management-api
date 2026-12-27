using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Schedule;

/// <summary>When one class period starts and ends.</summary>
public class Bell : BaseEntity
{
    public byte PairNumber { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}

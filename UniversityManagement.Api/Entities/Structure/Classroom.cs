using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Schedule;

namespace UniversityManagement.Api.Entities.Structure;

public class Classroom : BaseEntity
{
    public int Number { get; set; }
    public string? Name { get; set; }
    public int ClassroomTypeId { get; set; }
    public int BuildingId { get; set; }
    public short? Floor { get; set; }
    public short? Capacity { get; set; }
    public string? Equipment { get; set; }

    public ClassroomType ClassroomType { get; set; } = null!;
    public Building Building { get; set; } = null!;
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

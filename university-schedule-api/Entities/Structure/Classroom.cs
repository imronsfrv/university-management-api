using university_schedule_api.Entities.Schedule;

namespace university_schedule_api.Entities.Structure;

public class Classroom
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string? Name { get; set; }
    public int ClassroomTypeId { get; set; }

    public ClassroomType ClassroomType { get; set; } = null!;
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

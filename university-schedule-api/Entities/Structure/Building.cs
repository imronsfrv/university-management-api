using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Structure;

public class Building : NamedEntity
{
    public string? Address { get; set; }

    public ICollection<Classroom> Classrooms { get; } = [];
}

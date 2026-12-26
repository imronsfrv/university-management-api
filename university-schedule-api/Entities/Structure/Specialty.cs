using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Entities.Structure;

public class Specialty : BaseEntity
{
    /// <summary>The official code of the programme; unlike the name, it is unique.</summary>
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;
    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;
    public ICollection<Group> Groups { get; } = [];
    public ICollection<Curriculum> Curricula { get; } = [];
}

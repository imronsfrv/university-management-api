using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Curricula;

namespace university_schedule_api.Entities.Structure;

public class Specialty : BaseEntity
{
    public string Name { get; set; } = null!;
    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;
    public ICollection<Group> Groups { get; } = [];
    public ICollection<Curriculum> Curricula { get; } = [];
}

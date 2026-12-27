using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Curricula;

namespace UniversityManagement.Api.Entities.Structure;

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

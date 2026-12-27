using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Structure;

public class Building : NamedEntity
{
    public string? Address { get; set; }

    public ICollection<Classroom> Classrooms { get; } = [];
}

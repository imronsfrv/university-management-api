using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Structure;

public class Department : NamedEntity
{
    public int FacultyId { get; set; }

    public Faculty Faculty { get; set; } = null!;
    public ICollection<Teacher> Teachers { get; } = [];
    public ICollection<Specialty> Specialties { get; } = [];
}

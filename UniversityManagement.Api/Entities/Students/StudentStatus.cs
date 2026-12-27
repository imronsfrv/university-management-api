using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Students;

public class StudentStatus : NamedEntity
{
    public StudentStatusKey Key { get; set; }

    public ICollection<Student> Students { get; } = [];
}

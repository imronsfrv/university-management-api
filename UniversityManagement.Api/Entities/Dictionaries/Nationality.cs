using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Dictionaries;

public class Nationality : NamedEntity
{
    public ICollection<Teacher> Teachers { get; } = [];
    public ICollection<Student> Students { get; } = [];
}

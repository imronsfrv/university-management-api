using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Dictionaries;

public class Position : NamedEntity
{
    public ICollection<Teacher> Teachers { get; } = [];
}

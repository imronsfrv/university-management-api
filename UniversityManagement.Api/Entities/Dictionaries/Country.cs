using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Students;

namespace UniversityManagement.Api.Entities.Dictionaries;

public class Country : NamedEntity
{
    /// <summary>Students born in the country.</summary>
    public ICollection<Student> Students { get; } = [];

    public ICollection<Student> Citizens { get; } = [];
}

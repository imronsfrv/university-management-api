using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Entities.Dictionaries;

public class Country : NamedEntity
{
    /// <summary>Students born in the country.</summary>
    public ICollection<Student> Students { get; } = [];

    public ICollection<Student> Citizens { get; } = [];
}

using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Entities.Dictionaries;

public class Country : NamedEntity
{
    public ICollection<Student> Students { get; } = [];
}

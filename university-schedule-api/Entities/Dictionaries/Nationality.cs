using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Dictionaries;

public class Nationality : NamedEntity
{
    public ICollection<Teacher> Teachers { get; } = [];
    public ICollection<Student> Students { get; } = [];
}

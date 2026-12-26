using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Dictionaries;

public class Position : NamedEntity
{
    public ICollection<Teacher> Teachers { get; } = [];
}

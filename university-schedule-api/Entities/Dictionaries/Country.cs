using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Entities.Dictionaries;

public class Country : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<Student> Students { get; } = [];
}

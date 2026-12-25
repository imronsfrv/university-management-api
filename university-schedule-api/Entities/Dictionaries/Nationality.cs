using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Dictionaries;

public class Nationality : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<Teacher> Teachers { get; } = [];
    public ICollection<Student> Students { get; } = [];
}

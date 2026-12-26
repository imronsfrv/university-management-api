using university_schedule_api.Entities.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.Entities.Students;

public class StudentStatus : NamedEntity
{
    public StudentStatusKey Key { get; set; }

    public ICollection<Student> Students { get; } = [];
}

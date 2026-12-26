using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Students;

public class StudentStatus : NamedEntity
{
    public ICollection<Student> Students { get; } = [];
}

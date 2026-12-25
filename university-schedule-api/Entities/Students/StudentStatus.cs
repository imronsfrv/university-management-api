using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Students;

public class StudentStatus : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<Student> Students { get; } = [];
}

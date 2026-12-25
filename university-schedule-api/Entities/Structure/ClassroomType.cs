using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Structure;

public class ClassroomType : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<Classroom> Classrooms { get; } = [];
}

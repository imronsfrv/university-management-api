using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Structure;

public class ClassroomType : NamedEntity
{
    public ICollection<Classroom> Classrooms { get; } = [];
}

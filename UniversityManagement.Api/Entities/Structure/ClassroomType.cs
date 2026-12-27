using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Structure;

public class ClassroomType : NamedEntity
{
    public ICollection<Classroom> Classrooms { get; } = [];
}

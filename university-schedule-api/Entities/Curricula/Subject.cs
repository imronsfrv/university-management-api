using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Curricula;

public class Subject : NamedEntity
{
    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}

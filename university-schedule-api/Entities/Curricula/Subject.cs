using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Curricula;

public class Subject : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}

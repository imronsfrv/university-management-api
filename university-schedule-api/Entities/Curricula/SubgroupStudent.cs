using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;

namespace university_schedule_api.Entities.Curricula;

/// <summary>A student who attends the classes of a subgroup.</summary>
public class SubgroupStudent : BaseEntity
{
    public int StudentId { get; set; }
    public int TeachingAssignmentId { get; set; }

    public Student Student { get; set; } = null!;
    public TeachingAssignment TeachingAssignment { get; set; } = null!;
}

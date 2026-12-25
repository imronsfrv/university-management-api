using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Entities.Students;

public class Enrollment : BaseEntity
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public DateOnly EnrolledOn { get; set; }
    public DateOnly? ExpelledOn { get; set; }

    public Group Group { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

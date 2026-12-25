using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Entities.Students;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public DateOnly EnrolledOn { get; set; }
    public DateOnly? ExpelledOn { get; set; }

    public Group Group { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

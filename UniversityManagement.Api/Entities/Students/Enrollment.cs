using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Entities.Students;

public class Enrollment : BaseEntity
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public DateOnly EnrolledOn { get; set; }
    public DateOnly? ExpelledOn { get; set; }

    public Group Group { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

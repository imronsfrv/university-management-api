using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Curricula;

public class Semester : BaseEntity
{
    public int AcademicYearId { get; set; }
    public byte Number { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
}

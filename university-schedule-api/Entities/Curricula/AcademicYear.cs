using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Curricula;

public class AcademicYear : BaseEntity
{
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<Semester> Semesters { get; } = [];
}

using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Curricula;

public class AcademicYear : NamedEntity
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<Semester> Semesters { get; } = [];
}

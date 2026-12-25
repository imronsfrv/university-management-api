using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Dictionaries;

namespace university_schedule_api.Entities.Grading;

public class Assessment : BaseEntity
{
    public int TeachingAssignmentId { get; set; }
    public int ControlFormId { get; set; }
    public string Name { get; set; } = null!;
    public DateOnly? Date { get; set; }

    public TeachingAssignment TeachingAssignment { get; set; } = null!;
    public ControlForm ControlForm { get; set; } = null!;
    public ICollection<Grade> Grades { get; } = [];
}

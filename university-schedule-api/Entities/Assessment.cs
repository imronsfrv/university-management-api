namespace university_schedule_api.Entities;

public class Assessment
{
    public int Id { get; set; }
    public int TeachingAssignmentId { get; set; }
    public int ControlFormId { get; set; }
    public string Name { get; set; } = null!;
    public DateOnly? Date { get; set; }

    public TeachingAssignment TeachingAssignment { get; set; } = null!;
    public ControlForm ControlForm { get; set; } = null!;
    public ICollection<Grade> Grades { get; } = [];
}

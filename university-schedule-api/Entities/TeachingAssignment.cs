namespace university_schedule_api.Entities;

public class TeachingAssignment
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
    public int GroupId { get; set; }
    public byte PlanSemester { get; set; }
    public int SemesterId { get; set; }

    public Group Group { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public ICollection<Assessment> Assessments { get; } = [];
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

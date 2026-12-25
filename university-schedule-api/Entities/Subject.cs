namespace university_schedule_api.Entities;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}

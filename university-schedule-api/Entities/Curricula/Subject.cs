namespace university_schedule_api.Entities.Curricula;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}

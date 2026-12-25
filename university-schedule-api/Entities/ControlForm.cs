namespace university_schedule_api.Entities;

public class ControlForm
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public bool IsPassFail { get; set; }

    public ICollection<Assessment> Assessments { get; } = [];
    public ICollection<CurriculumItem> CurriculumItems { get; } = [];
}

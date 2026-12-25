namespace university_schedule_api.Entities;

public class Specialty
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;
    public ICollection<Group> Groups { get; } = [];
    public ICollection<Curriculum> Curricula { get; } = [];
}

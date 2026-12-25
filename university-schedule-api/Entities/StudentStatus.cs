namespace university_schedule_api.Entities;

public class StudentStatus
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Student> Students { get; } = [];
}

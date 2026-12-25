namespace university_schedule_api.Entities;

public class Nationality
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Teacher> Teachers { get; } = [];
    public ICollection<Student> Students { get; } = [];
}

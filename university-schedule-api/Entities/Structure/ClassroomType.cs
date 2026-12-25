namespace university_schedule_api.Entities.Structure;

public class ClassroomType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Classroom> Classrooms { get; } = [];
}

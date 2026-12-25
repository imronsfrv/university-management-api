using university_schedule_api.Entities.Students;

namespace university_schedule_api.Entities.Dictionaries;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Student> Students { get; } = [];
}

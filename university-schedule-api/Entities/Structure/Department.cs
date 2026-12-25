using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Structure;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int FacultyId { get; set; }

    public Faculty Faculty { get; set; } = null!;
    public ICollection<Teacher> Teachers { get; } = [];
    public ICollection<Specialty> Specialties { get; } = [];
}

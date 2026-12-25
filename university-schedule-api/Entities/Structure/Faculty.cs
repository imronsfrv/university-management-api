using university_schedule_api.Entities.Access;

namespace university_schedule_api.Entities.Structure;

public class Faculty
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Department> Departments { get; } = [];
    public ICollection<UserRole> UserRoles { get; } = [];
}

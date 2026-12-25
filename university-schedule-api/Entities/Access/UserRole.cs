using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Entities.Access;

public class UserRole : BaseEntity
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int? FacultyId { get; set; }

    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public Faculty? Faculty { get; set; }
}

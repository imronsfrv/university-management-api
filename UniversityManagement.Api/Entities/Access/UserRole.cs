using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Structure;

namespace UniversityManagement.Api.Entities.Access;

public class UserRole : BaseEntity
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
    public int? FacultyId { get; set; }

    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public Faculty? Faculty { get; set; }
}

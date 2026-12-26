using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Enums;

namespace university_schedule_api.Entities.Access;

/// <summary>A right given to one user, in addition to the rights of their roles.</summary>
public class UserPermission : BaseEntity
{
    public int UserId { get; set; }
    public int PermissionId { get; set; }
    public PermissionScope Scope { get; set; }
    public int? FacultyId { get; set; }

    public User User { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
    public Faculty? Faculty { get; set; }
}

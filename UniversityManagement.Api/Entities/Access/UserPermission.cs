using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Access;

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

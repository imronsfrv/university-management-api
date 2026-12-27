using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Access;

public class Role : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Title { get; set; } = null!;
    public bool RequiresFaculty { get; set; }

    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<RolePermission> RolePermissions { get; } = [];
}

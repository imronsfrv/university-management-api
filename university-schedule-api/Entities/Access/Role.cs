using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Access;

public class Role : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Title { get; set; } = null!;
    public bool RequiresFaculty { get; set; }

    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<RolePermission> RolePermissions { get; } = [];
}

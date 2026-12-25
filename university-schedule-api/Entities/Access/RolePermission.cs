using university_schedule_api.Enums;

namespace university_schedule_api.Entities.Access;

public class RolePermission
{
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
    public PermissionScope Scope { get; set; }

    public Permission Permission { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

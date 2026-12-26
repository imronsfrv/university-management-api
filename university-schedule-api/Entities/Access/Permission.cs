using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Access;

public class Permission : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;

    public ICollection<RolePermission> RolePermissions { get; } = [];
    public ICollection<UserPermission> UserPermissions { get; } = [];
}

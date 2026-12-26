using university_schedule_api.Entities.Access;
using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Structure;

public class Faculty : BaseEntity
{
    public string Name { get; set; } = null!;

    public ICollection<Department> Departments { get; } = [];
    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<UserPermission> UserPermissions { get; } = [];
}

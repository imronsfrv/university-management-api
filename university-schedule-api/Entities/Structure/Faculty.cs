using university_schedule_api.Entities.Access;
using university_schedule_api.Entities.Common;

namespace university_schedule_api.Entities.Structure;

public class Faculty : NamedEntity
{
    public ICollection<Department> Departments { get; } = [];
    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<UserPermission> UserPermissions { get; } = [];
}

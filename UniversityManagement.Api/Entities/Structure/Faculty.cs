using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Structure;

public class Faculty : NamedEntity
{
    public ICollection<Department> Departments { get; } = [];
    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<UserPermission> UserPermissions { get; } = [];
}

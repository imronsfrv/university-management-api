using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Access;

public class UserQuery : PageRequest
{
    public bool IncludeDeleted { get; set; }
    public bool? IsActive { get; set; }
    public int? RoleId { get; set; }
}

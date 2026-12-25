using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Access;

public class UserQuery : PageRequest
{
    public bool IncludeDeleted { get; set; }
    public bool? IsActive { get; set; }
    public int? RoleId { get; set; }
}

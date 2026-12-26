using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Structure;

public class DepartmentQuery : PageRequest
{
    public int? FacultyId { get; set; }
}

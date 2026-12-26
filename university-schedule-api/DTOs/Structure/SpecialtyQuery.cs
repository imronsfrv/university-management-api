using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Structure;

public class SpecialtyQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? DepartmentId { get; set; }
}

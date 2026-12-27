using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Structure;

public class SpecialtyQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? DepartmentId { get; set; }
}

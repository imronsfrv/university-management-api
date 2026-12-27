using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Structure;

public class DepartmentQuery : PageRequest
{
    public int? FacultyId { get; set; }
}

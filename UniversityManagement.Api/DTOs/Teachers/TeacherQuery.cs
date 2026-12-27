using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Teachers;

public class TeacherQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? DepartmentId { get; set; }
    public int? PositionId { get; set; }
}

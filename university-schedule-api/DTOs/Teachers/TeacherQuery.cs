using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Teachers;

public class TeacherQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? DepartmentId { get; set; }
    public int? PositionId { get; set; }
}

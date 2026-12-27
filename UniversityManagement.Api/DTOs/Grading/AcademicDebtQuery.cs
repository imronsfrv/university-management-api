using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

public class AcademicDebtQuery : PageRequest
{
    public int? StudentId { get; set; }
    public int? GroupId { get; set; }
    public int? FacultyId { get; set; }
    public int? SubjectId { get; set; }
    public int? SemesterId { get; set; }
    public AcademicDebtReason? Reason { get; set; }
}

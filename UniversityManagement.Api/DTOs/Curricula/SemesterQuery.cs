using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Curricula;

public class SemesterQuery : PageRequest
{
    public int? AcademicYearId { get; set; }
}

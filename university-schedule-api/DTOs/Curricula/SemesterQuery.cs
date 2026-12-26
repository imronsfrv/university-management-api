using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Curricula;

public class SemesterQuery : PageRequest
{
    public int? AcademicYearId { get; set; }
}

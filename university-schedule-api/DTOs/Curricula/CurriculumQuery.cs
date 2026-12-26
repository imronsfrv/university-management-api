using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Curricula;

public class CurriculumQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? SpecialtyId { get; set; }
    public short? AdmissionYear { get; set; }
    public StudyForm? StudyForm { get; set; }
}

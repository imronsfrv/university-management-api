using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Curricula;

public class CurriculumQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? SpecialtyId { get; set; }
    public short? AdmissionYear { get; set; }
    public StudyForm? StudyForm { get; set; }
}

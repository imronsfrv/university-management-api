using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Structure;

public class GroupQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? DepartmentId { get; set; }
    public int? SpecialtyId { get; set; }
    public int? EducationTypeId { get; set; }
    public StudyForm? StudyForm { get; set; }
    public byte? Course { get; set; }
    public short? AdmissionYear { get; set; }
}

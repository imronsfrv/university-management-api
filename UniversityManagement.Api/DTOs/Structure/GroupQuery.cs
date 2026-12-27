using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Structure;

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

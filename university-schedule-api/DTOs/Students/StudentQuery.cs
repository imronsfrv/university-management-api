using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Students;

/// <summary>The group filters look at the current group, or at the last one.</summary>
public class StudentQuery : PageRequest
{
    public int? FacultyId { get; set; }
    public int? SpecialtyId { get; set; }
    public int? GroupId { get; set; }
    public byte? Course { get; set; }
    public StudyForm? StudyForm { get; set; }
    public int? StatusId { get; set; }
}

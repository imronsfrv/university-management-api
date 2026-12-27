using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Curricula;

public class CurriculumItemQuery : PageRequest
{
    public int? CurriculumId { get; set; }
    public int? SubjectId { get; set; }
    public byte? Semester { get; set; }

    /// <summary>Both semesters of the course.</summary>
    public byte? Course { get; set; }
}

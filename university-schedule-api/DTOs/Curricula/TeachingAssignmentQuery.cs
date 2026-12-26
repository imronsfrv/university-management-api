using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Curricula;

public class TeachingAssignmentQuery : PageRequest
{
    public int? CurriculumItemId { get; set; }
    public int? GroupId { get; set; }
    public int? TeacherId { get; set; }
    public int? SubjectId { get; set; }
    public int? AcademicYearId { get; set; }
    public int? SemesterId { get; set; }
    public LoadType? LoadType { get; set; }
}

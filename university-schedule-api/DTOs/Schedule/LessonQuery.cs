using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Schedule;

public class LessonQuery : PageRequest
{
    public int? GroupId { get; set; }
    public int? TeacherId { get; set; }
    public int? SubjectId { get; set; }
    public int? SemesterId { get; set; }
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive.</summary>
    public DateOnly? DateTo { get; set; }
}

using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Schedule;

public class ScheduleEntryQuery : PageRequest
{
    public int? GroupId { get; set; }

    /// <summary>Pairs of this subgroup together with those of the whole group.</summary>
    public byte? Subgroup { get; set; }

    public int? TeacherId { get; set; }
    public int? ClassroomId { get; set; }
    public int? SubjectId { get; set; }
    public int? SemesterId { get; set; }
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive.</summary>
    public DateOnly? DateTo { get; set; }

    public DayOfWeek? DayOfWeek { get; set; }
}

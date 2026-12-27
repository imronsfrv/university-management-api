using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Attendances;

/// <summary>Which pairs and students are looked at; shared by the marks and the statistics.</summary>
public class AttendanceFilter : PageRequest
{
    public int? StudentId { get; set; }
    public int? GroupId { get; set; }
    public int? FacultyId { get; set; }
    public int? SubjectId { get; set; }
    public int? SemesterId { get; set; }
    public int? TeacherId { get; set; }
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive.</summary>
    public DateOnly? DateTo { get; set; }
}

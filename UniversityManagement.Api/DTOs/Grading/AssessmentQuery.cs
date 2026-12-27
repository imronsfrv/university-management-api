using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

public class AssessmentQuery : PageRequest
{
    public int? TeachingAssignmentId { get; set; }
    public int? GroupId { get; set; }
    public int? SubjectId { get; set; }
    public int? SemesterId { get; set; }

    /// <summary>The teacher of the assignment the assessment belongs to.</summary>
    public int? TeacherId { get; set; }

    public AssessmentKind? Kind { get; set; }
    public bool? IsClosed { get; set; }
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive.</summary>
    public DateOnly? DateTo { get; set; }
}

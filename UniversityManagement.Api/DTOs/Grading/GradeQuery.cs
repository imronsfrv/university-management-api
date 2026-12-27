using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

public class GradeQuery : GradeFilter
{
    public int? AssessmentId { get; set; }
    public AssessmentKind? Kind { get; set; }
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive.</summary>
    public DateOnly? DateTo { get; set; }
}

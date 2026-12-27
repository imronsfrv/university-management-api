using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>Which results are looked at; shared by the results and the statistics.</summary>
public class GradeFilter : PageRequest
{
    public int? StudentId { get; set; }

    /// <summary>The group the result was given in.</summary>
    public int? GroupId { get; set; }

    public int? SubjectId { get; set; }
    public int? SemesterId { get; set; }
}

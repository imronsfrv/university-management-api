using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Grading;

/// <summary>
/// One occasion on which students are graded. An exam, a credit or a coursework is also a statement,
/// and each retake of it is an assessment of its own with the next attempt number.
/// </summary>
public class Assessment : BaseEntity
{
    public int TeachingAssignmentId { get; set; }
    public int ControlFormId { get; set; }
    public AssessmentKind Kind { get; set; }
    public string Name { get; set; } = null!;
    public DateOnly Date { get; set; }

    /// <summary>1 for the first time, 2 and 3 for the retakes.</summary>
    public byte Attempt { get; set; } = 1;

    /// <summary>When the statement was closed; its results cannot change after that.</summary>
    public DateTime? ClosedAt { get; set; }

    public TeachingAssignment TeachingAssignment { get; set; } = null!;
    public ControlForm ControlForm { get; set; } = null!;
    public ICollection<Grade> Grades { get; } = [];
}

using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Students;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Grading;

/// <summary>The result of a student: a mark from 2 to 5, pass or fail, or an absence.</summary>
public class Grade : BaseEntity
{
    public int AssessmentId { get; set; }
    public int StudentId { get; set; }
    public byte? Score { get; set; }
    public bool? IsPassed { get; set; }
    public bool IsAbsent { get; set; }
    public int TeacherId { get; set; }
    public DateOnly GradedOn { get; set; }

    public Assessment Assessment { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Students;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Grading;

public class Grade : BaseEntity
{
    public int AssessmentId { get; set; }
    public int StudentId { get; set; }
    public byte Attempt { get; set; } = 1;
    public byte? Score { get; set; }
    public bool? IsPassed { get; set; }
    public bool IsAbsent { get; set; }
    public int TeacherId { get; set; }
    public DateOnly GradedOn { get; set; }

    public Assessment Assessment { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public Student Student { get; set; } = null!;
}

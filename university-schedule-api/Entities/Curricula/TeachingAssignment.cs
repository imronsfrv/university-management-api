using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Grading;
using university_schedule_api.Entities.Schedule;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Curricula;

public class TeachingAssignment : BaseEntity
{
    public int SubjectId { get; set; }
    public int TeacherId { get; set; }
    public int GroupId { get; set; }
    public byte PlanSemester { get; set; }
    public int SemesterId { get; set; }

    public Group Group { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public ICollection<Assessment> Assessments { get; } = [];
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

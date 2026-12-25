using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Dictionaries;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Entities.Teachers;

namespace university_schedule_api.Entities.Schedule;

public class ScheduleEntry : BaseEntity
{
    public byte Week { get; set; }
    public DateOnly Date { get; set; }
    public byte PairNumber { get; set; }
    public int GroupId { get; set; }
    public int TeacherId { get; set; }
    public int TeachingAssignmentId { get; set; }
    public int ClassroomId { get; set; }
    public int LessonTypeId { get; set; }
    public byte? Subgroup { get; set; }

    public Classroom Classroom { get; set; } = null!;
    public LessonType LessonType { get; set; } = null!;
    public Group Group { get; set; } = null!;
    public TeachingAssignment TeachingAssignment { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public Lesson? Lesson { get; set; }
}

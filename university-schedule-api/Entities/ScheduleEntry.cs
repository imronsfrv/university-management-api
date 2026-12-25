namespace university_schedule_api.Entities;

public class ScheduleEntry
{
    public int Id { get; set; }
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

using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Entities.Teachers;

namespace UniversityManagement.Api.Entities.Schedule;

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

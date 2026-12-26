using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Grading;
using university_schedule_api.Entities.Schedule;
using university_schedule_api.Entities.Structure;
using university_schedule_api.Entities.Teachers;
using university_schedule_api.Enums;

namespace university_schedule_api.Entities.Curricula;

/// <summary>Who teaches one kind of hours of a curriculum item to a group.</summary>
public class TeachingAssignment : BaseEntity
{
    public int CurriculumItemId { get; set; }
    public int TeacherId { get; set; }
    public int GroupId { get; set; }

    /// <summary>The calendar semester, which follows from the group and the item.</summary>
    public int SemesterId { get; set; }

    public LoadType LoadType { get; set; }

    /// <summary>1 or 2; without it the whole group.</summary>
    public byte? Subgroup { get; set; }

    /// <summary>Groups with the same number listen to a lecture together.</summary>
    public byte? Stream { get; set; }

    public CurriculumItem CurriculumItem { get; set; } = null!;
    public Group Group { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public ICollection<Assessment> Assessments { get; } = [];
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
    public ICollection<SubgroupStudent> SubgroupStudents { get; } = [];
}

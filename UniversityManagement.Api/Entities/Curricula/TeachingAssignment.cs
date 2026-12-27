using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Entities.Teachers;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Curricula;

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

using university_schedule_api.Entities.Access;
using university_schedule_api.Entities.Common;
using university_schedule_api.Entities.Curricula;
using university_schedule_api.Entities.Dictionaries;
using university_schedule_api.Entities.Grading;
using university_schedule_api.Entities.Schedule;
using university_schedule_api.Entities.Structure;

namespace university_schedule_api.Entities.Teachers;

public class Teacher : BaseEntity
{
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string? Gender { get; set; }
    public int? NationalityId { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? MaritalStatus { get; set; }
    public short ChildrenCount { get; set; }
    public string? AcademicDegree { get; set; }
    public string? AcademicTitle { get; set; }
    public string? Position { get; set; }
    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;
    public Nationality? Nationality { get; set; }
    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<TeacherDocument> TeacherDocuments { get; } = [];
    public ICollection<Lesson> Lessons { get; } = [];
    public ICollection<Grade> Grades { get; } = [];
    public User? User { get; set; }
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

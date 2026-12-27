using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Entities.Structure;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Teachers;

public class Teacher : BaseEntity
{
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public Gender? Gender { get; set; }
    public int? NationalityId { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? MaritalStatus { get; set; }
    public short ChildrenCount { get; set; }
    public string? AcademicDegree { get; set; }
    public string? AcademicTitle { get; set; }
    public int PositionId { get; set; }
    public decimal Rate { get; set; }
    public string? Specialization { get; set; }
    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;
    public Nationality? Nationality { get; set; }
    public Position Position { get; set; } = null!;
    public ICollection<TeachingAssignment> TeachingAssignments { get; } = [];
    public ICollection<TeacherDocument> TeacherDocuments { get; } = [];
    public ICollection<Lesson> Lessons { get; } = [];
    public ICollection<Grade> Grades { get; } = [];
    public User? User { get; set; }
    public ICollection<ScheduleEntry> ScheduleEntries { get; } = [];
}

using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Teachers;

/// <summary>The whole card: an update replaces every field.</summary>
public class TeacherRequest
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? MiddleName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public Gender? Gender { get; set; }
    public int? NationalityId { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? MaritalStatus { get; set; }
    public short ChildrenCount { get; set; }
    public int DepartmentId { get; set; }
    public int PositionId { get; set; }

    /// <summary>1 is a full-time job, 0.5 is half of it.</summary>
    public decimal Rate { get; set; }

    public string? Specialization { get; set; }
    public string? AcademicDegree { get; set; }
    public string? AcademicTitle { get; set; }
}

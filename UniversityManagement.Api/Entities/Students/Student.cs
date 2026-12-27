using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Entities.Common;
using UniversityManagement.Api.Entities.Curricula;
using UniversityManagement.Api.Entities.Dictionaries;
using UniversityManagement.Api.Entities.Grading;
using UniversityManagement.Api.Entities.Schedule;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Entities.Students;

public class Student : BaseEntity
{
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public DateOnly BirthDate { get; set; }
    public Gender Gender { get; set; }
    public int? NationalityId { get; set; }
    public int? BirthCountryId { get; set; }
    public int? CitizenshipCountryId { get; set; }
    public string? Region { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? VillageCouncil { get; set; }
    public string? Village { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    [AuditMasked]
    public byte[]? Photo { get; set; }
    public string? Education { get; set; }
    public bool IsMilitaryLiable { get; set; }
    public string? MilitaryBranch { get; set; }
    public string? MilitaryUnit { get; set; }
    public string? MilitaryRank { get; set; }
    public bool? IsOrphan { get; set; }
    public bool? HasDisability { get; set; }
    public string? MaritalStatus { get; set; }
    public short ChildrenCount { get; set; }
    public int StatusId { get; set; }

    public Nationality? Nationality { get; set; }
    public StudentStatus Status { get; set; } = null!;
    public Country? BirthCountry { get; set; }
    public Country? CitizenshipCountry { get; set; }
    public ICollection<StudentDocument> StudentDocuments { get; } = [];
    public ICollection<Grade> Grades { get; } = [];
    public User? User { get; set; }
    public ICollection<Attendance> Attendances { get; } = [];
    public ICollection<SubgroupStudent> Subgroups { get; } = [];
    public ICollection<StudentParent> StudentParents { get; } = [];
    public ICollection<Enrollment> Enrollments { get; } = [];
    public ICollection<StudentMovement> Movements { get; } = [];
}

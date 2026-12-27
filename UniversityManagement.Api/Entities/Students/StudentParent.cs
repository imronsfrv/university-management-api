using UniversityManagement.Api.Entities.Common;

namespace UniversityManagement.Api.Entities.Students;

public class StudentParent : BaseEntity
{
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public int StudentId { get; set; }
    public string Relationship { get; set; } = null!;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public Student Student { get; set; } = null!;
}

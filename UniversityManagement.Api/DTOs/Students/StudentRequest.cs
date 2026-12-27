using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Students;

/// <summary>
/// Personal data. The group and the status change only by orders; the photo and the sensitive data
/// have their own endpoints.
/// </summary>
public class StudentRequest
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? MiddleName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public Gender? Gender { get; set; }
    public int? NationalityId { get; set; }
    public int? CitizenshipCountryId { get; set; }
    public int? BirthCountryId { get; set; }
    public string? Region { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? VillageCouncil { get; set; }
    public string? Village { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Education { get; set; }
    public bool IsMilitaryLiable { get; set; }
    public string? MilitaryBranch { get; set; }
    public string? MilitaryUnit { get; set; }
    public string? MilitaryRank { get; set; }
    public string? MaritalStatus { get; set; }
    public short ChildrenCount { get; set; }
}

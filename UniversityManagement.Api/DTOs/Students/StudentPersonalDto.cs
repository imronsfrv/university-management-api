using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Students;

/// <summary>Seen by the student and by those who keep the records of the faculty.</summary>
public record StudentPersonalDto(
    DateOnly BirthDate,
    Gender Gender,
    int? NationalityId,
    string? NationalityName,
    int? CitizenshipCountryId,
    string? CitizenshipCountryName,
    int? BirthCountryId,
    string? BirthCountryName,
    string? Region,
    string? City,
    string? District,
    string? VillageCouncil,
    string? Village,
    string? Address,
    string? Education,
    bool IsMilitaryLiable,
    string? MilitaryBranch,
    string? MilitaryUnit,
    string? MilitaryRank,
    string? MaritalStatus,
    short ChildrenCount);

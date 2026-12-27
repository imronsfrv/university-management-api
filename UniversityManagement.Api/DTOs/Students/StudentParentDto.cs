using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Students;

public record StudentParentDto(
    int Id,
    int StudentId,
    string LastName,
    string FirstName,
    string? MiddleName,
    string Relationship,
    string? Address,
    string? Phone,
    string? Email) : ResourceDto(Id);

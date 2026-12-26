using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Students;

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

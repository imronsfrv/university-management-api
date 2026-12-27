namespace UniversityManagement.Api.DTOs.Students;

public record StudentParentRequest(
    int StudentId,
    string LastName,
    string FirstName,
    string? MiddleName,
    string Relationship,
    string? Address,
    string? Phone,
    string? Email);

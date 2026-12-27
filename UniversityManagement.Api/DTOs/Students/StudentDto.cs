using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Students;

/// <summary>
/// The short card, which is all a teacher sees. A single student also comes with
/// <see cref="Personal"/> (null without the right to it) and <see cref="Access"/>.
/// </summary>
public record StudentDto(
    int Id,
    string LastName,
    string FirstName,
    string? MiddleName,
    int StatusId,
    string StatusName,
    StudentGroupDto? Group,
    string? Phone,
    string? Email) : ResourceDto(Id)
{
    public StudentPersonalDto? Personal { get; init; }
    public StudentAccessDto? Access { get; init; }
}

using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Teachers;

/// <summary>Seen by the teacher and by those who keep the records of teachers.</summary>
public record TeacherPersonalDto(
    DateOnly? BirthDate,
    Gender? Gender,
    int? NationalityId,
    string? NationalityName,
    string? Address,
    string? MaritalStatus,
    short ChildrenCount);

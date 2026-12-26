using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Students;

/// <summary>The current group of a student, or the last one after an expulsion or a graduation.</summary>
public record StudentGroupDto(
    int Id,
    string Name,
    byte Course,
    StudyForm StudyForm,
    int SpecialtyId,
    string SpecialtyName,
    int FacultyId,
    string FacultyName);

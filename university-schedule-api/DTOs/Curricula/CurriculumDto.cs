using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Curricula;

public record CurriculumDto(
    int Id,
    string Name,
    int SpecialtyId,
    string SpecialtyCode,
    string SpecialtyName,
    int FacultyId,
    string FacultyName,
    short AdmissionYear,
    StudyForm StudyForm) : ResourceDto(Id);

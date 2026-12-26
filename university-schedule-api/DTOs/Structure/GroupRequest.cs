using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Structure;

public record GroupRequest(
    string Name,
    int SpecialtyId,
    int EducationTypeId,
    StudyForm StudyForm,
    byte Course,
    short AdmissionYear);

using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Curricula;

public record CurriculumRequest(string Name, int SpecialtyId, short AdmissionYear, StudyForm StudyForm);

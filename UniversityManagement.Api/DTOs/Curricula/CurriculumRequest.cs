using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Curricula;

public record CurriculumRequest(string Name, int SpecialtyId, short AdmissionYear, StudyForm StudyForm);

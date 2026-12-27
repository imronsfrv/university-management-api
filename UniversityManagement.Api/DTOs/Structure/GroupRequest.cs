using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Structure;

public record GroupRequest(
    string Name,
    int SpecialtyId,
    int EducationTypeId,
    StudyForm StudyForm,
    byte Course,
    short AdmissionYear);

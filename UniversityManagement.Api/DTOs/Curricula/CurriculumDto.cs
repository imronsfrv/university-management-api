using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Curricula;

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

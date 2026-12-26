using university_schedule_api.DTOs.Common;
using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Structure;

public record GroupDto(
    int Id,
    string Name,
    int SpecialtyId,
    string SpecialtyCode,
    string SpecialtyName,
    int DepartmentId,
    string DepartmentName,
    int FacultyId,
    string FacultyName,
    int EducationTypeId,
    string EducationTypeName,
    StudyForm StudyForm,
    byte Course,
    short? AdmissionYear) : ResourceDto(Id);

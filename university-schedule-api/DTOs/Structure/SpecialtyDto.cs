using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Structure;

public record SpecialtyDto(
    int Id,
    string Code,
    string Name,
    int DepartmentId,
    string DepartmentName,
    int FacultyId,
    string FacultyName) : ResourceDto(Id);

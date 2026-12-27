using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Structure;

public record SpecialtyDto(
    int Id,
    string Code,
    string Name,
    int DepartmentId,
    string DepartmentName,
    int FacultyId,
    string FacultyName) : ResourceDto(Id);

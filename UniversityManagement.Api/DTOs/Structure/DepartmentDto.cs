using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Structure;

public record DepartmentDto(int Id, string Name, int FacultyId, string FacultyName) : ResourceDto(Id);

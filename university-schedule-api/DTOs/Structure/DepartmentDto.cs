using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Structure;

public record DepartmentDto(int Id, string Name, int FacultyId, string FacultyName) : ResourceDto(Id);

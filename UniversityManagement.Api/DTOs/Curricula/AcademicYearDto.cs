using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Curricula;

public record AcademicYearDto(int Id, string Name, DateOnly StartDate, DateOnly EndDate) : ResourceDto(Id);

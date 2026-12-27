using UniversityManagement.Api.DTOs.Common;

namespace UniversityManagement.Api.DTOs.Curricula;

public record SemesterDto(
    int Id,
    int AcademicYearId,
    string AcademicYearName,
    byte Number,
    DateOnly StartDate,
    DateOnly EndDate) : ResourceDto(Id);

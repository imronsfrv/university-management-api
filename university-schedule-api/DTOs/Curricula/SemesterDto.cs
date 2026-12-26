using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Curricula;

public record SemesterDto(
    int Id,
    int AcademicYearId,
    string AcademicYearName,
    byte Number,
    DateOnly StartDate,
    DateOnly EndDate) : ResourceDto(Id);

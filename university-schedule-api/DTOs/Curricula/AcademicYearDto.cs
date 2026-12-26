using university_schedule_api.DTOs.Common;

namespace university_schedule_api.DTOs.Curricula;

public record AcademicYearDto(int Id, string Name, DateOnly StartDate, DateOnly EndDate) : ResourceDto(Id);

namespace university_schedule_api.DTOs.Curricula;

public record SemesterRequest(int AcademicYearId, byte Number, DateOnly StartDate, DateOnly EndDate);

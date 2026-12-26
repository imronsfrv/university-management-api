namespace university_schedule_api.DTOs.Curricula;

public record AcademicYearRequest(string Name, DateOnly StartDate, DateOnly EndDate);

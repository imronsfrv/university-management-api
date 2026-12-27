namespace UniversityManagement.Api.DTOs.Curricula;

public record AcademicYearRequest(string Name, DateOnly StartDate, DateOnly EndDate);

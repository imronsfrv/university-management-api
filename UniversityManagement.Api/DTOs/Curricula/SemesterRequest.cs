namespace UniversityManagement.Api.DTOs.Curricula;

public record SemesterRequest(int AcademicYearId, byte Number, DateOnly StartDate, DateOnly EndDate);

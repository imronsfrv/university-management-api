namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="Result">The result in words.</param>
public record GradeCardAttemptDto(
    byte Attempt,
    DateOnly Date,
    byte? Score,
    bool? IsPassed,
    bool IsAbsent,
    string? Result,
    string TeacherName);

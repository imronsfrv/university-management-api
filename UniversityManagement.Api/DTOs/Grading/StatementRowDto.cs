namespace UniversityManagement.Api.DTOs.Grading;

/// <param name="Result">The result in words, as it is printed; empty until it is given.</param>
public record StatementRowDto(
    int Number, int StudentId, string StudentName, byte? Score, bool? IsPassed, bool IsAbsent, string? Result);

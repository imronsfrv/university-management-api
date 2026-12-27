namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>The result of the last attempt.</summary>
/// <param name="Result">The same in words.</param>
public record GroupGradeDto(byte? Score, bool? IsPassed, bool IsAbsent, byte Attempt, string? Result);

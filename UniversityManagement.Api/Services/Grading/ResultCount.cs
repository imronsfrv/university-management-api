namespace UniversityManagement.Api.Services.Grading;

/// <summary>How many times one result was given.</summary>
public record ResultCount(byte? Score, bool? IsPassed, bool IsAbsent, int Count = 1);

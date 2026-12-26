namespace university_schedule_api.Services.Grading;

/// <summary>How many times one result was given.</summary>
public record ResultCount(byte? Score, bool? IsPassed, bool IsAbsent, int Count = 1);

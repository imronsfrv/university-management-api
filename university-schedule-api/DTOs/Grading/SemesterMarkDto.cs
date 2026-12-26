using university_schedule_api.Enums;

namespace university_schedule_api.DTOs.Grading;

/// <summary>A mark given during the semester.</summary>
public record SemesterMarkDto(
    int AssessmentId,
    AssessmentKind Kind,
    string Name,
    DateOnly Date,
    byte? Score,
    bool? IsPassed,
    bool IsAbsent);

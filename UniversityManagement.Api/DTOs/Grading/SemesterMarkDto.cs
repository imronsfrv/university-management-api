using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>A mark given during the semester.</summary>
public record SemesterMarkDto(
    int AssessmentId,
    AssessmentKind Kind,
    string Name,
    DateOnly Date,
    byte? Score,
    bool? IsPassed,
    bool IsAbsent);

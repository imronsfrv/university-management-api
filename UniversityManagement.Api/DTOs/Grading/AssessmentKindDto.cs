using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

/// <param name="HasStatement">It is closed, printed and retaken as a statement.</param>
public record AssessmentKindDto(string Name, AssessmentKind Key, bool HasStatement);

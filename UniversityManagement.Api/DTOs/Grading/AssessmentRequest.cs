using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Grading;

/// <param name="Name">May be empty for an exam, a credit or a coursework: the control form names it.</param>
/// <param name="ControlFormId">May be empty for <c>Final</c>: the curriculum sets it.</param>
public record AssessmentRequest(
    int TeachingAssignmentId,
    AssessmentKind Kind,
    DateOnly Date,
    string? Name = null,
    int? ControlFormId = null);

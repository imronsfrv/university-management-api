namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>One of the three: a mark, pass or fail, or an absence. None of them removes the result.</summary>
/// <param name="Score">From 2 to 5.</param>
/// <param name="IsPassed">Instead of the mark when the control form is pass or fail.</param>
public record GradeMarkRequest(int StudentId, byte? Score = null, bool? IsPassed = null, bool IsAbsent = false);

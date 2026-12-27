namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>
/// The final results of one student, group or subject: exams, credits and courseworks, each with its
/// last attempt.
/// </summary>
public record GradeStatisticsDto(int Id, string Name, GradeTotalsDto Totals);

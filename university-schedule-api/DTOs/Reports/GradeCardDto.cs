using university_schedule_api.DTOs.Grading;

namespace university_schedule_api.DTOs.Reports;

/// <summary>Everything about the final results of a student: all the attempts, the averages and the debts.</summary>
public record GradeCardDto(
    ReportStudentDto Student,
    IReadOnlyList<GradeCardSemesterDto> Semesters,
    GradeTotalsDto Totals,
    IReadOnlyList<AcademicDebtDto> Debts);

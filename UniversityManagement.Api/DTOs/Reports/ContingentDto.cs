namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>How many students there are today, by faculty and course.</summary>
public record ContingentDto(
    DateOnly Date, IReadOnlyList<ContingentFacultyDto> Faculties, ContingentFiguresDto Totals);

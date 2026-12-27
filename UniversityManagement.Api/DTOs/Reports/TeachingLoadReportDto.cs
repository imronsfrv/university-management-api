using UniversityManagement.Api.DTOs.Curricula;

namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>The hours teachers are assigned to and those they have given.</summary>
/// <param name="PairHours">How many academic hours one held pair counts as.</param>
public record TeachingLoadReportDto(
    string AcademicYearName,
    byte? SemesterNumber,
    int PairHours,
    IReadOnlyList<TeachingLoadReportRowDto> Teachers,
    TeachingLoadHours Planned,
    TeachingLoadHours Held,
    double? HeldPercent);

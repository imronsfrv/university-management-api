using UniversityManagement.Api.DTOs.Attendances;

namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>The marked pairs of the period; who has none is not listed.</summary>
/// <param name="GroupName">Set when the report is about one group.</param>
/// <param name="SubjectName">Set when the report is about one subject.</param>
public record AttendanceReportDto(
    DateOnly DateFrom,
    DateOnly DateTo,
    string? GroupName,
    string? SubjectName,
    IReadOnlyList<AttendanceStatisticsDto> Rows,
    AttendanceTotalsDto Totals);

using UniversityManagement.Api.DTOs.Curricula;

namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="Held">Pairs given instead of a colleague count for the one who gave them.</param>
/// <param name="HeldPercent">Empty when nothing is planned.</param>
public record TeachingLoadReportRowDto(
    int TeacherId,
    string TeacherName,
    string DepartmentName,
    string PositionName,
    decimal Rate,
    TeachingLoadHours Planned,
    TeachingLoadHours Held,
    double? HeldPercent);

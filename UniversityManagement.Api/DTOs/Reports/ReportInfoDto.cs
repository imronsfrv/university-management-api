namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>A report the user may open.</summary>
/// <param name="Key">The last part of its address, after <c>reports/</c>.</param>
/// <param name="ForStudent">It is about one student, whose id is a part of the address.</param>
public record ReportInfoDto(string Key, string Name, bool ForStudent = false);

namespace UniversityManagement.Api.DTOs.Reports;

/// <param name="PlanSemester">The number of the semester in the curriculum.</param>
public record RecordBookSemesterDto(
    byte PlanSemester, int Course, string AcademicYearName, IReadOnlyList<RecordBookEntryDto> Entries);

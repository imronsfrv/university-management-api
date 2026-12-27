namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>The record book: only what the student has passed, as in the paper one.</summary>
public record RecordBookDto(ReportStudentDto Student, IReadOnlyList<RecordBookSemesterDto> Semesters);

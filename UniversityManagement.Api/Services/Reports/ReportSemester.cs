namespace UniversityManagement.Api.Services.Reports;

/// <param name="YearStart">The calendar year the academic one begins in.</param>
public record ReportSemester(
    int Id, string YearName, int YearStart, byte Number, DateOnly StartDate, DateOnly EndDate)
{
    /// <summary>The course a group admitted in this year is in; the same rule as for the curricula.</summary>
    public int CourseOf(int admissionYear) => YearStart - admissionYear + 1;
}

using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

/// <summary>Lines that several documents share.</summary>
public static class ReportLines
{
    public static PrintedDetail Period(DateOnly from, DateOnly to) =>
        new("Период", $"{from:dd.MM.yyyy} - {to:dd.MM.yyyy}");

    public static string Semester(int course, byte planSemester, string academicYear) =>
        $"Курс {course}, семестр {planSemester} ({academicYear})";

    public static IReadOnlyList<PrintedDetail> Grades(GradeTotalsDto totals) =>
    [
        new("Средний балл", totals.Average),
        new("Успеваемость, %", totals.SuccessPercent),
        new("Качество знаний, %", totals.QualityPercent)
    ];
}

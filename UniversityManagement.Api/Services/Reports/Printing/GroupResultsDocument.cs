using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

public static class GroupResultsDocument
{
    public static PrintedDocument Of(GroupResultsDto report) => new()
    {
        Title = $"Успеваемость групп, {report.AcademicYearName}, семестр {report.SemesterNumber}",
        IsLandscape = true,
        Columns =
        [
            new("Группа", 2), new("Факультет", 3), new("Специальность", 3), new("Курс"),
            new("5"), new("4"), new("3"), new("2"), new("Зачтено", 1.4f), new("Не зачтено", 1.4f), new("Неявка", 1.3f),
            new("Средний балл", 1.4f), new("Успеваемость, %", 2), new("Качество, %", 1.6f)
        ],
        Sections =
        [
            new(null,
            [
                .. report.Groups.Select(g => PrintedRow.Of(
                    [g.GroupName, g.FacultyName, g.SpecialtyName, g.Course, .. Figures(g.Totals)])),
                PrintedRow.Total(["Всего", null, null, null, .. Figures(report.Totals)])
            ])
        ]
    };

    private static object?[] Figures(GradeTotalsDto t) =>
    [
        t.Excellent, t.Good, t.Satisfactory, t.Unsatisfactory, t.Passed, t.NotPassed, t.Absent,
        t.Average, t.SuccessPercent, t.QualityPercent
    ];
}

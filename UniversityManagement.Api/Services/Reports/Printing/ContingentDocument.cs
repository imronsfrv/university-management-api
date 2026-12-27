using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

public static class ContingentDocument
{
    public static PrintedDocument Of(ContingentDto report) => new()
    {
        Title = $"Контингент студентов на {report.Date:dd.MM.yyyy}",
        SectionTitle = "Факультет",
        Columns =
        [
            new("Курс", 1.5f), new("Групп"), new("Студентов", 1.3f), new("Учатся"), new("В академ. отпуске", 1.4f),
            new("Мужчин", 1.1f), new("Женщин", 1.1f), new("Очная"), new("Очно-заочная", 1.3f), new("Заочная", 1.1f)
        ],
        Sections =
        [
            .. report.Faculties.Select(f => new PrintedSection(f.FacultyName,
            [
                .. f.Courses.Select(c => PrintedRow.Of([c.Course, .. Figures(c.Figures)])),
                PrintedRow.Total(["Всего", .. Figures(f.Totals)])
            ])),
            new("Итого", [PrintedRow.Total(["Всего", .. Figures(report.Totals)])])
        ]
    };

    private static object?[] Figures(ContingentFiguresDto f) =>
        [f.Groups, f.Students, f.Studying, f.OnLeave, f.Male, f.Female, f.FullTime, f.Mixed, f.Extramural];
}

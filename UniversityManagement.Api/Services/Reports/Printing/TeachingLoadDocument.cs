using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

/// <summary>Two lines for each teacher: the plan and what has been held.</summary>
public static class TeachingLoadDocument
{
    public static PrintedDocument Of(TeachingLoadReportDto report) => new()
    {
        Title = $"Нагрузка преподавателей, {report.AcademicYearName}"
            + (report.SemesterNumber is { } number ? $", семестр {number}" : ""),
        IsLandscape = true,
        Details = [new("Часов в одной паре", report.PairHours)],
        Columns =
        [
            new("Преподаватель", 4), new("Кафедра", 3), new("Должность", 2.5f), new("Ставка", 1.3f), new("Часы", 1.2f),
            new("Лекции", IsVertical: true), new("Практические", IsVertical: true),
            new("Семинары", IsVertical: true), new("Лабораторные", IsVertical: true),
            new("Консультации", IsVertical: true), new("Зачёты", IsVertical: true),
            new("Экзамены", IsVertical: true), new("Рейтинг", IsVertical: true),
            new("Другие работы", IsVertical: true), new("Всего", IsVertical: true),
            new("Выполнено, %", IsVertical: true)
        ],
        Sections =
        [
            new(null,
            [
                .. report.Teachers.SelectMany(t => new[]
                {
                    PrintedRow.Of([.. Who(t), "План", .. Figures(t.Planned), null]),
                    PrintedRow.Of([.. Who(t), "Факт", .. Figures(t.Held), t.HeldPercent])
                }),
                PrintedRow.Total(["Всего", null, null, null, "План", .. Figures(report.Planned), null]),
                PrintedRow.Total(["Всего", null, null, null, "Факт", .. Figures(report.Held), report.HeldPercent])
            ])
        ]
    };

    private static object?[] Who(TeachingLoadReportRowDto t) =>
        [t.TeacherName, t.DepartmentName, t.PositionName, t.Rate];

    private static object?[] Figures(TeachingLoadHours h) =>
    [
        h.Lecture, h.Practice, h.Seminar, h.Lab, h.Consultation, h.Credit, h.Exam, h.Rating, h.Other, h.Total
    ];
}

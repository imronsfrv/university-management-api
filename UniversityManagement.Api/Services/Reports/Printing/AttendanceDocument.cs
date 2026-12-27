using UniversityManagement.Api.DTOs.Attendances;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

public static class AttendanceDocument
{
    public static PrintedDocument OfStudents(AttendanceReportDto report) =>
        Of(report, $"Посещаемость группы {report.GroupName}", "Студент");

    public static PrintedDocument OfGroups(AttendanceReportDto report) =>
        Of(report, "Посещаемость групп", "Группа");

    private static PrintedDocument Of(AttendanceReportDto report, string title, string name) => new()
    {
        Title = title,
        Details =
        [
            ReportLines.Period(report.DateFrom, report.DateTo),
            .. report.SubjectName is null ? [] : new[] { new PrintedDetail("Предмет", report.SubjectName) }
        ],
        Columns =
        [
            new(name, 4), new("Отмечено пар", 1.3f), new("Был"), new("Опоздал", 1.2f), new("Пропустил", 1.4f),
            new("По уважительной причине", 1.8f), new("Посещаемость, %", 2)
        ],
        Sections =
        [
            new(null,
            [
                .. report.Rows.Select(r => PrintedRow.Of([r.Name, .. Figures(r)])),
                PrintedRow.Total(["Всего", .. Figures(report.Totals)])
            ])
        ]
    };

    private static object?[] Figures(AttendanceTotalsDto t) =>
        [t.Total, t.Present, t.Late, t.Absent, t.Excused, t.Total == 0 ? null : t.Percent];
}

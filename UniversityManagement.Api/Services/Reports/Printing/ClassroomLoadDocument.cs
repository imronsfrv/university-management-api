using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

public static class ClassroomLoadDocument
{
    public static PrintedDocument Of(ClassroomLoadDto report) => new()
    {
        Title = "Загрузка аудиторий",
        Details =
        [
            ReportLines.Period(report.DateFrom, report.DateTo),
            new("Возможно пар в одной аудитории", report.AvailablePairs)
        ],
        Columns =
        [
            new("Корпус", 3), new("Аудитория"), new("Название", 3), new("Тип", 3), new("Мест"),
            new("Занято пар", 1.2f), new("Загрузка, %", 1.4f)
        ],
        Sections =
        [
            new(null,
            [
                .. report.Classrooms.Select(c => PrintedRow.Of(
                    c.BuildingName, c.Number, c.Name, c.TypeName, c.Capacity, c.UsedPairs, c.Percent)),
                PrintedRow.Total("Всего", null, null, null, null, report.UsedPairs, report.Percent)
            ])
        ]
    };
}

using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Exports;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Services.Reports.Printing;

public static class GroupGradesDocument
{
    public static PrintedDocument Of(GroupGradesDto report) => new()
    {
        Title = $"Сводная ведомость группы {report.GroupName}, {report.AcademicYearName}, "
            + $"семестр {report.SemesterNumber}",
        IsLandscape = true,
        Details =
        [
            new("Факультет", report.FacultyName),
            new("Специальность", $"{report.SpecialtyCode} {report.SpecialtyName}"),
            new("Курс", report.Course)
        ],
        Columns =
        [
            new("№", 0.6f),
            new("Студент", 5),
            .. report.Subjects.Select(s => new PrintedColumn(TitleOf(s), IsVertical: true)),
            new("Средний балл", IsVertical: true)
        ],
        Sections =
        [
            new(null,
            [
                .. report.Students.Select((s, index) => PrintedRow.Of(
                [
                    index + 1,
                    s.StudentName,
                    .. s.Results.Select(r => r is null ? null : GradeTexts.Short(r.Score, r.IsPassed, r.IsAbsent)),
                    s.Totals.Average
                ])),
                Total("Средний балл", report, t => t.Average),
                Total("Успеваемость, %", report, t => t.SuccessPercent),
                Total("Качество знаний, %", report, t => t.QualityPercent)
            ])
        ]
    };

    private static string TitleOf(GroupGradesSubjectDto subject) => subject.Kind == AssessmentKind.Coursework
        ? $"{subject.SubjectName} (курсовая)"
        : $"{subject.SubjectName} ({subject.ControlFormName.ToLowerInvariant()})";

    private static PrintedRow Total(string title, GroupGradesDto report, Func<GradeTotalsDto, double?> figure) =>
        PrintedRow.Total(
            [null, title, .. report.Subjects.Select(s => (object?)figure(s.Totals)), figure(report.Totals)]);
}

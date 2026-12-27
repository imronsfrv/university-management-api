using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Enums;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

public static class GradeCardDocument
{
    public static PrintedDocument Of(GradeCardDto card) => new()
    {
        Title = $"Карточка успеваемости: {card.Student.Name}",
        Details = StudentLines.Of(card.Student),
        SectionTitle = "Семестр",
        Columns =
        [
            new("Предмет", 4), new("Форма контроля", 2), new("Часы"), new("Попытки", 4), new("Итог", 2.8f),
            new("Преподаватель", 3)
        ],
        Sections = card.Semesters
            .Select(s => new PrintedSection(
                ReportLines.Semester(s.Course, s.PlanSemester, s.AcademicYearName),
                [
                    .. s.Courses.Select(c => PrintedRow.Of(
                        c.SubjectName,
                        c.ControlFormName,
                        c.Hours,
                        string.Join("; ", c.Attempts.Select(a => $"{a.Date:dd.MM.yyyy} {a.Result}")),
                        c.Attempts[^1].Result,
                        c.Attempts[^1].TeacherName)),
                    PrintedRow.Total("Средний балл за семестр", null, null, null, s.Totals.Average, null)
                ]))
            .ToList(),
        Totals =
        [
            .. ReportLines.Grades(card.Totals),
            new("Задолженности", card.Debts.Count == 0 ? "нет" : string.Join("; ", card.Debts.Select(TextOf)))
        ]
    };

    private static string TextOf(AcademicDebtDto debt) => debt.Kind == AssessmentKind.Coursework
        ? $"{debt.SubjectName}, курсовая (семестр {debt.PlanSemester})"
        : $"{debt.SubjectName} (семестр {debt.PlanSemester})";
}

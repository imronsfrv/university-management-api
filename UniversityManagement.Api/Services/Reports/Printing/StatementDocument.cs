using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

/// <summary>The statement of an exam, a credit or a coursework; an open one is printed as a blank.</summary>
public static class StatementDocument
{
    public static PrintedDocument Of(StatementDto statement) => new()
    {
        Title = $"{statement.Title} № {statement.Number}",
        Details =
        [
            new("Факультет", statement.FacultyName),
            new("Специальность", $"{statement.SpecialtyCode} {statement.SpecialtyName}"),
            new("Группа", $"{statement.GroupName}, курс {statement.Course}"),
            new("Учебный год", $"{statement.AcademicYearName}, семестр {statement.SemesterNumber}"),
            new("Предмет", $"{statement.SubjectName}, {statement.Hours} ч."),
            new("Форма контроля", statement.ControlFormName),
            new("Сдача", statement.Attempt == 1 ? "первая" : $"пересдача {statement.Attempt - 1}"),
            new("Дата проведения", statement.Date),
            new("Преподаватель", string.Join(", ", statement.Examiners))
        ],
        Columns = [new("№", 0.5f), new("Студент", 5), new("Результат", 2.5f), new("Подпись преподавателя", 2.5f)],
        Sections =
        [
            new(null, statement.Students
                .Select(s => PrintedRow.Of(
                    s.Number, s.StudentName, s.Score is { } score ? $"{score} ({s.Result})" : s.Result, null))
                .ToList())
        ],
        Totals = [.. Counts(statement), .. ReportLines.Grades(statement.Totals)],
        Signatures = ["Преподаватель", "Декан"]
    };

    private static IEnumerable<PrintedDetail> Counts(StatementDto statement)
    {
        var totals = statement.Totals;
        return statement.IsPassFail
            ?
            [
                new("Зачтено", totals.Passed),
                new("Не зачтено", totals.NotPassed),
                new("Неявка", totals.Absent)
            ]
            :
            [
                new("Отлично", totals.Excellent),
                new("Хорошо", totals.Good),
                new("Удовлетворительно", totals.Satisfactory),
                new("Неудовлетворительно", totals.Unsatisfactory),
                new("Неявка", totals.Absent)
            ];
    }
}

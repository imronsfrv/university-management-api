using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Exports;

namespace UniversityManagement.Api.Services.Reports.Printing;

public static class RecordBookDocument
{
    public static PrintedDocument Of(RecordBookDto book) => new()
    {
        Title = $"Зачётная книжка: {book.Student.Name}",
        Details = StudentLines.Of(book.Student),
        SectionTitle = "Семестр",
        Columns =
        [
            new("Предмет", 4), new("Форма контроля", 2), new("Часы"), new("Результат", 2.6f),
            new("Дата", 1.7f), new("Преподаватель", 3)
        ],
        Sections = book.Semesters
            .Select(s => new PrintedSection(
                ReportLines.Semester(s.Course, s.PlanSemester, s.AcademicYearName),
                s.Entries
                    .Select(e => PrintedRow.Of(
                        e.SubjectName, e.ControlFormName, e.Hours, e.Result, e.Date, e.TeacherName))
                    .ToList()))
            .ToList(),
        Signatures = ["Декан"]
    };
}

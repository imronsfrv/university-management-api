using university_schedule_api.DTOs.Reports;
using university_schedule_api.Services.Exports;
using university_schedule_api.Services.Structure;

namespace university_schedule_api.Services.Reports.Printing;

public static class StudentLines
{
    public static IReadOnlyList<PrintedDetail> Of(ReportStudentDto student) =>
    [
        new("Студент", student.Name),
        new("Факультет", student.FacultyName),
        new("Специальность", $"{student.SpecialtyCode} {student.SpecialtyName}"),
        new("Группа", student.GroupName),
        new("Курс", student.Course),
        new("Форма обучения", StudyForms.All.Single(f => f.Key == student.StudyForm).Name),
        new("Статус", student.StatusName)
    ];
}

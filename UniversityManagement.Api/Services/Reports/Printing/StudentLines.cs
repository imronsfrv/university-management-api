using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Exports;
using UniversityManagement.Api.Services.Structure;

namespace UniversityManagement.Api.Services.Reports.Printing;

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

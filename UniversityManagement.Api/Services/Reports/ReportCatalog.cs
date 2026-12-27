using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Reports;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Services.Reports;

/// <summary>Which reports the user may open.</summary>
public class ReportCatalog(AppDbContext db, ICurrentAccess current)
{
    private static readonly ReportInfoDto[] Common =
    [
        new("groupResults", "Успеваемость групп"),
        new("groupGrades", "Сводная ведомость группы"),
        new("attendance/students", "Посещаемость студентов группы"),
        new("attendance/groups", "Посещаемость групп"),
        new("teachingLoad", "Нагрузка преподавателей: план и факт")
    ];

    private static readonly ReportInfoDto[] University =
    [
        new("contingent", "Контингент студентов"),
        new("classroomLoad", "Загрузка аудиторий")
    ];

    private static readonly ReportInfoDto[] OfStudent =
    [
        new("students/{id}/recordBook", "Зачётная книжка", ForStudent: true),
        new("students/{id}/gradeCard", "Карточка успеваемости", ForStudent: true)
    ];

    public async Task<IReadOnlyList<ReportInfoDto>> GetAsync(CancellationToken cancellationToken)
    {
        var reports = current.User!.Find(PermissionNames.ReportsRead);
        var userId = current.User.UserId;
        var ofStudent = !current.Granted!.OnlyOwn
            || await db.Users.AnyAsync(u => u.Id == userId && u.StudentId != null, cancellationToken);

        return
        [
            .. reports is null ? [] : Common,
            .. reports is null or { OnlyOwn: true } ? [] : University,
            .. ofStudent ? OfStudent : []
        ];
    }
}

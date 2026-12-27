using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.DTOs.Access;

namespace UniversityManagement.Api.Services.Access.Permissions;

/// <summary>
/// The sections of the interface, grouped by what people come to do. A section is offered to those who work in it:
/// the structure and the dictionaries are read by everyone in forms and filters, but only their editors need the pages.
/// </summary>
public static class Menu
{
    private static readonly MenuSectionDto Study = new("study", "Учёба");
    private static readonly MenuSectionDto Journal = new("journal", "Журнал");
    private static readonly MenuSectionDto Planning = new("planning", "Планирование");
    private static readonly MenuSectionDto Public = new("public", "Информация");
    private static readonly MenuSectionDto Service = new("service", "Управление");
    private static readonly MenuSectionDto Dictionaries = new("dictionaries", "Справочники");

    private static readonly (Func<UserAccess, bool> IsShown, MenuItemDto Item)[] Items =
    [
        (Has(PermissionNames.ScheduleRead), new MenuItemDto("schedule", "Расписание", Study)),
        (Has(PermissionNames.GroupsRead), new MenuItemDto("groups", "Группы", Study)),
        (SeesOtherStudents, new MenuItemDto("students", "Студенты", Study)),
        (HasBeyondOwn(PermissionNames.TeachersRead), new MenuItemDto("teachers", "Преподаватели", Study)),

        (Has(PermissionNames.LessonsRead), new MenuItemDto("lessons", "Проведённые занятия", Journal)),
        (SeesAssessments, new MenuItemDto("assessments", "Зачёты и экзамены", Journal)),
        (Has(PermissionNames.GradesRead), new MenuItemDto("grades", "Оценки", Journal)),
        (Has(PermissionNames.AttendanceRead), new MenuItemDto("attendance", "Посещаемость", Journal)),
        (Has(PermissionNames.GradesRead), new MenuItemDto("academicDebts", "Долги", Journal)),

        (Has(PermissionNames.CurriculaRead), new MenuItemDto("curricula", "Учебные планы", Planning)),
        (Has(PermissionNames.AssignmentsRead), new MenuItemDto("teachingAssignments", "Кто что ведёт", Planning)),
        (Has(PermissionNames.AssignmentsRead), new MenuItemDto("teachingLoad", "Нагрузка преподавателей", Planning)),

        (Everyone, new MenuItemDto("announcements", "Объявления", Public)),
        (Everyone, new MenuItemDto("normativeDocuments", "Документы", Public)),

        (Has(PermissionNames.ReportsRead), new MenuItemDto("reports", "Отчёты", Service)),
        (Has(PermissionNames.UsersRead), new MenuItemDto("users", "Пользователи", Service)),
        (Has(PermissionNames.AuditRead), new MenuItemDto("audit", "Журнал изменений", Service)),

        (Has(PermissionNames.StructureManage), new MenuItemDto("faculties", "Факультеты", Dictionaries)),
        (Has(PermissionNames.StructureManage), new MenuItemDto("departments", "Кафедры", Dictionaries)),
        (Has(PermissionNames.StructureManage), new MenuItemDto("specialties", "Специальности", Dictionaries)),
        (Has(PermissionNames.StructureManage), new MenuItemDto("buildings", "Корпуса", Dictionaries)),
        (Has(PermissionNames.StructureManage), new MenuItemDto("classrooms", "Аудитории", Dictionaries)),
        (Has(PermissionNames.ScheduleManage), new MenuItemDto("bells", "Расписание звонков", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("academicYears", "Учебные годы", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("semesters", "Семестры", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("subjects", "Предметы", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("lessonTypes", "Виды занятий", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("controlForms", "Формы контроля", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("educationTypes", "Виды образования", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("classroomTypes", "Типы аудиторий", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("positions", "Должности", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("countries", "Страны", Dictionaries)),
        (Has(PermissionNames.DictionariesManage), new MenuItemDto("nationalities", "Национальности", Dictionaries))
    ];

    public static IReadOnlyList<MenuItemDto> For(UserAccess user) => Items
        .Where(i => i.IsShown(user))
        .Select(i => i.Item)
        .ToList();

    private static bool Everyone(UserAccess user) => true;

    private static Func<UserAccess, bool> Has(string permission) => user => user.Find(permission) is not null;

    /// <summary>One's own card is in the profile, a list of one record is not worth a section.</summary>
    private static Func<UserAccess, bool> HasBeyondOwn(string permission) =>
        user => user.Find(permission) is { } access && (access.All || access.FacultyIds.Count > 0);

    /// <summary>A teacher's own students are those of their groups, a student's own is only the student.</summary>
    private static bool SeesOtherStudents(UserAccess user) =>
        HasBeyondOwn(PermissionNames.StudentsRead)(user)
        || user.Find(PermissionNames.StudentsRead) is not null && user.Find(PermissionNames.GroupsRead) is not null;

    /// <summary>A student reads only their own results: the list of assessments is always empty for them.</summary>
    private static bool SeesAssessments(UserAccess user) =>
        user.Find(PermissionNames.GradesManage) is not null || HasBeyondOwn(PermissionNames.GradesRead)(user);
}

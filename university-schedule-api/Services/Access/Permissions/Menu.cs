using university_schedule_api.Authorization;
using university_schedule_api.DTOs.Access;

namespace university_schedule_api.Services.Access.Permissions;

/// <summary>The sections of the interface and what each of them needs; later stages add theirs.</summary>
public static class Menu
{
    private static readonly MenuSectionDto Study = new("study", "Учебный процесс");
    private static readonly MenuSectionDto Dictionaries = new("dictionaries", "Справочники");
    private static readonly MenuSectionDto Public = new("public", "Страница для всех");
    private static readonly MenuSectionDto Service = new("service", "Сервис");

    private static readonly (Func<UserAccess, bool> IsShown, MenuItemDto Item)[] Items =
    [
        (Has(PermissionNames.StructureRead), new MenuItemDto("faculties", "Факультеты", Study)),
        (Has(PermissionNames.StructureRead), new MenuItemDto("departments", "Кафедры", Study)),
        (Has(PermissionNames.StructureRead), new MenuItemDto("specialties", "Специальности", Study)),
        (Has(PermissionNames.GroupsRead), new MenuItemDto("groups", "Учебные группы", Study)),
        (Has(PermissionNames.StudentsRead), new MenuItemDto("students", "Студенты", Study)),
        (Has(PermissionNames.TeachersRead), new MenuItemDto("teachers", "Преподаватели", Study)),
        (Has(PermissionNames.CurriculaRead), new MenuItemDto("curricula", "Учебные планы", Study)),
        (Has(PermissionNames.AssignmentsRead), new MenuItemDto("teachingAssignments", "Закрепление дисциплин", Study)),
        (Has(PermissionNames.AssignmentsRead), new MenuItemDto("teachingLoad", "Нагрузка преподавателей", Study)),
        (Has(PermissionNames.ScheduleRead), new MenuItemDto("schedule", "Расписание занятий", Study)),
        (Has(PermissionNames.LessonsRead), new MenuItemDto("lessons", "Проведённые занятия", Study)),
        (Has(PermissionNames.AttendanceRead), new MenuItemDto("attendance", "Посещаемость", Study)),
        (Has(PermissionNames.GradesRead), new MenuItemDto("grades", "Успеваемость", Study)),
        (Has(PermissionNames.GradesRead), new MenuItemDto("academicDebts", "Академические задолженности", Study)),
        (SeesAssessments, new MenuItemDto("assessments", "Контрольные мероприятия и ведомости", Study)),
        (Has(PermissionNames.StructureRead), new MenuItemDto("buildings", "Корпуса", Study)),
        (Has(PermissionNames.StructureRead), new MenuItemDto("classrooms", "Аудитории", Study)),

        (Has(PermissionNames.DictionariesRead), new MenuItemDto("lessonTypes", "Виды занятий", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("educationTypes", "Виды образования", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("classroomTypes", "Типы аудиторий", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("controlForms", "Формы контроля", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("subjects", "Предметы", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("countries", "Страны", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("nationalities", "Национальности", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("positions", "Должности", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("academicYears", "Учебные годы", Dictionaries)),
        (Has(PermissionNames.DictionariesRead), new MenuItemDto("semesters", "Семестры", Dictionaries)),

        (Everyone, new MenuItemDto("bells", "Расписание звонков", Public)),
        (Everyone, new MenuItemDto("announcements", "Объявления", Public)),
        (Everyone, new MenuItemDto("normativeDocuments", "Нормативные документы", Public)),

        (Has(PermissionNames.ReportsRead), new MenuItemDto("reports", "Отчёты", Service)),
        (Has(PermissionNames.UsersRead), new MenuItemDto("users", "Пользователи", Service)),
        (Has(PermissionNames.AuditRead), new MenuItemDto("audit", "Журнал изменений", Service))
    ];

    public static IReadOnlyList<MenuItemDto> For(UserAccess user) => Items
        .Where(i => i.IsShown(user))
        .Select(i => i.Item)
        .ToList();

    private static bool Everyone(UserAccess user) => true;

    private static Func<UserAccess, bool> Has(string permission) => user => user.Find(permission) is not null;

    /// <summary>A student reads only their own results: the list of assessments is always empty for them.</summary>
    private static bool SeesAssessments(UserAccess user) =>
        user.Find(PermissionNames.GradesManage) is not null
        || user.Find(PermissionNames.GradesRead) is { } access && (access.All || access.FacultyIds.Count > 0);
}

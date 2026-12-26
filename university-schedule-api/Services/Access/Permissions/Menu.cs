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

    /// <summary>Without a permission the item is shown to everyone.</summary>
    private static readonly (string? Permission, MenuItemDto Item)[] Items =
    [
        (PermissionNames.StructureRead, new MenuItemDto("faculties", "Факультеты", Study)),
        (PermissionNames.StructureRead, new MenuItemDto("departments", "Кафедры", Study)),
        (PermissionNames.StructureRead, new MenuItemDto("specialties", "Специальности", Study)),
        (PermissionNames.GroupsRead, new MenuItemDto("groups", "Учебные группы", Study)),
        (PermissionNames.StudentsRead, new MenuItemDto("students", "Студенты", Study)),
        (PermissionNames.TeachersRead, new MenuItemDto("teachers", "Преподаватели", Study)),
        (PermissionNames.CurriculaRead, new MenuItemDto("curricula", "Учебные планы", Study)),
        (PermissionNames.AssignmentsRead, new MenuItemDto("teachingAssignments", "Закрепление дисциплин", Study)),
        (PermissionNames.AssignmentsRead, new MenuItemDto("teachingLoad", "Нагрузка преподавателей", Study)),
        (PermissionNames.ScheduleRead, new MenuItemDto("schedule", "Расписание занятий", Study)),
        (PermissionNames.LessonsRead, new MenuItemDto("lessons", "Проведённые занятия", Study)),
        (PermissionNames.AttendanceRead, new MenuItemDto("attendance", "Посещаемость", Study)),
        (PermissionNames.GradesRead, new MenuItemDto("grades", "Успеваемость", Study)),
        (PermissionNames.GradesRead, new MenuItemDto("academicDebts", "Академические задолженности", Study)),
        (PermissionNames.GradesRead, new MenuItemDto("assessments", "Контрольные мероприятия и ведомости", Study)),
        (PermissionNames.StructureRead, new MenuItemDto("buildings", "Корпуса", Study)),
        (PermissionNames.StructureRead, new MenuItemDto("classrooms", "Аудитории", Study)),

        (PermissionNames.DictionariesRead, new MenuItemDto("lessonTypes", "Виды занятий", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("educationTypes", "Виды образования", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("classroomTypes", "Типы аудиторий", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("controlForms", "Формы контроля", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("subjects", "Предметы", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("countries", "Страны", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("nationalities", "Национальности", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("positions", "Должности", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("academicYears", "Учебные годы", Dictionaries)),
        (PermissionNames.DictionariesRead, new MenuItemDto("semesters", "Семестры", Dictionaries)),

        (null, new MenuItemDto("bells", "Расписание звонков", Public)),
        (null, new MenuItemDto("announcements", "Объявления", Public)),
        (null, new MenuItemDto("normativeDocuments", "Нормативные документы", Public)),

        (PermissionNames.ReportsRead, new MenuItemDto("reports", "Отчёты", Service)),
        (PermissionNames.UsersRead, new MenuItemDto("users", "Пользователи", Service)),
        (PermissionNames.AuditRead, new MenuItemDto("audit", "Журнал изменений", Service))
    ];

    public static IReadOnlyList<MenuItemDto> For(UserAccess user) => Items
        .Where(i => i.Permission is null || user.Find(i.Permission) is not null)
        .Select(i => i.Item)
        .ToList();
}

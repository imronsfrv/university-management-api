using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Authorization;

/// <summary>Names from the table Разрешения that the code refers to; each stage adds its own.</summary>
public static class PermissionNames
{
    public const string UsersRead = "users.read";
    public const string UsersManage = "users.manage";
    public const string RolesManage = "roles.manage";
    public const string AuditRead = "audit.read";
    public const string DictionariesRead = "dictionaries.read";
    public const string DictionariesManage = "dictionaries.manage";
    public const string StructureRead = "structure.read";
    public const string StructureManage = "structure.manage";
    public const string GroupsRead = "groups.read";
    public const string GroupsManage = "groups.manage";
    public const string StudentsRead = "students.read";
    public const string StudentsManage = "students.manage";
    public const string StudentsDocumentsRead = "students.documents.read";
    public const string StudentsDocumentsManage = "students.documents.manage";
    public const string StudentsSensitiveRead = "students.sensitive.read";
    public const string StudentsSensitiveManage = "students.sensitive.manage";
    public const string StudentsPhotoRead = "students.photo.read";
    public const string StudentsPhotoManage = "students.photo.manage";
    public const string TeachersRead = "teachers.read";
    public const string TeachersManage = "teachers.manage";
    public const string TeachersDocumentsRead = "teachers.documents.read";
    public const string TeachersDocumentsManage = "teachers.documents.manage";
    public const string CurriculaRead = "curricula.read";
    public const string CurriculaManage = "curricula.manage";
    public const string AssignmentsRead = "assignments.read";
    public const string AssignmentsManage = "assignments.manage";
    public const string ScheduleRead = "schedule.read";
    public const string ScheduleManage = "schedule.manage";
    public const string LessonsRead = "lessons.read";
    public const string LessonsManage = "lessons.manage";
    public const string AttendanceRead = "attendance.read";
    public const string AttendanceManage = "attendance.manage";
    public const string GradesRead = "grades.read";
    public const string GradesManage = "grades.manage";
    public const string GradesReopen = "grades.reopen";
    public const string AnnouncementsManage = "announcements.manage";
    public const string ReportsRead = "reports.read";

    // Nothing limits these records to a faculty or to "own" ones, so only the All scope makes sense.
    private static readonly string[] Unlimited =
    [
        UsersRead, UsersManage, RolesManage, AuditRead,
        DictionariesRead, DictionariesManage, StructureRead, StructureManage,
        ScheduleManage, GradesReopen, AnnouncementsManage
    ];

    public static IReadOnlyList<PermissionScope> ScopesOf(string permission) => Unlimited.Contains(permission)
        ? [PermissionScope.All]
        : [PermissionScope.All, PermissionScope.Faculty, PermissionScope.Own];
}

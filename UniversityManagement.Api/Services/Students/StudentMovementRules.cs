using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Students;

/// <summary>Which orders may follow each status, and what status each of them gives.</summary>
public static class StudentMovementRules
{
    public static IReadOnlyList<StudentMovementType> AllowedFor(StudentStatusKey status) => status switch
    {
        StudentStatusKey.Studying =>
        [
            StudentMovementType.Transferred, StudentMovementType.AcademicLeave,
            StudentMovementType.Expelled, StudentMovementType.Graduated
        ],
        StudentStatusKey.AcademicLeave =>
        [
            StudentMovementType.Transferred, StudentMovementType.ReturnedFromLeave, StudentMovementType.Expelled
        ],
        StudentStatusKey.Expelled => [StudentMovementType.Reinstated],
        _ => []
    };

    public static StudentStatusKey StatusAfter(StudentMovementType type, StudentStatusKey before) => type switch
    {
        // A transfer keeps the status: one may be moved while on leave.
        StudentMovementType.Transferred => before,
        StudentMovementType.AcademicLeave => StudentStatusKey.AcademicLeave,
        StudentMovementType.Expelled => StudentStatusKey.Expelled,
        StudentMovementType.Graduated => StudentStatusKey.Graduated,
        _ => StudentStatusKey.Studying
    };
}

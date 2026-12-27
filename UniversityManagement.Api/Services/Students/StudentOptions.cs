using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Students;

/// <summary>How the interface shows the fixed choices of the student forms.</summary>
public static class StudentOptions
{
    public static IReadOnlyList<GenderDto> Genders { get; } =
    [
        new("Мужской", Gender.Male),
        new("Женский", Gender.Female)
    ];

    public static IReadOnlyList<StudentMovementTypeDto> MovementTypes { get; } =
    [
        new("Зачисление", StudentMovementType.Enrolled),
        new("Перевод в другую группу", StudentMovementType.Transferred),
        new("Академический отпуск", StudentMovementType.AcademicLeave),
        new("Выход из академического отпуска", StudentMovementType.ReturnedFromLeave),
        new("Отчисление", StudentMovementType.Expelled),
        new("Восстановление", StudentMovementType.Reinstated),
        new("Выпуск", StudentMovementType.Graduated)
    ];
}

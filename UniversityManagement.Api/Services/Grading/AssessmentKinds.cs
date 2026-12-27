using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Grading;

public static class AssessmentKinds
{
    /// <summary>The first time and two retakes; the database has the same limit.</summary>
    public const byte MaxAttempts = 3;

    /// <summary>Those that end with a statement: it is closed, printed and retaken.</summary>
    public static readonly IReadOnlyList<AssessmentKind> WithStatement =
        [AssessmentKind.Final, AssessmentKind.Coursework];

    /// <summary>How the interface shows each kind.</summary>
    public static IReadOnlyList<AssessmentKindDto> All { get; } =
    [
        new("Текущая оценка", AssessmentKind.Current, false),
        new("Модуль, рубежный контроль", AssessmentKind.Module, false),
        new("Экзамен или зачёт", AssessmentKind.Final, true),
        new("Курсовая", AssessmentKind.Coursework, true)
    ];
}

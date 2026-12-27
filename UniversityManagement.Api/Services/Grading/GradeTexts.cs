using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Grading;

/// <summary>How results are written in a printed statement.</summary>
public static class GradeTexts
{
    public static string Title(AssessmentKind kind) => kind == AssessmentKind.Coursework
        ? "Ведомость защиты курсовых"
        : "Зачётно-экзаменационная ведомость";

    public static string? Of(byte? score, bool? isPassed, bool isAbsent) => (score, isPassed, isAbsent) switch
    {
        (_, _, true) => "неявка",
        (5, _, _) => "отлично",
        (4, _, _) => "хорошо",
        (3, _, _) => "удовлетворительно",
        (2, _, _) => "неудовлетворительно",
        (_, true, _) => "зачтено",
        (_, false, _) => "не зачтено",
        _ => null
    };

    /// <summary>For a narrow cell: the mark itself, or a short word.</summary>
    public static object? Short(byte? score, bool? isPassed, bool isAbsent) => (score, isPassed, isAbsent) switch
    {
        (_, _, true) => "н/я",
        ({ } mark, _, _) => mark,
        (_, true, _) => "зач.",
        (_, false, _) => "незач.",
        _ => null
    };
}

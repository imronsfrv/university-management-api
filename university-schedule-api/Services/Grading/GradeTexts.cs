using university_schedule_api.Enums;

namespace university_schedule_api.Services.Grading;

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
}

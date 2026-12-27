namespace UniversityManagement.Api.Enums;

/// <summary>What an assessment is for; stored by name in <c>КонтрольныеМероприятия.Вид</c>.</summary>
public enum AssessmentKind
{
    /// <summary>A mark for everyday work.</summary>
    Current,

    /// <summary>A module, or any other check in the middle of the semester.</summary>
    Module,

    /// <summary>The exam or the credit the curriculum ends the subject with.</summary>
    Final,

    Coursework
}

namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>The buttons of an assessment besides editing and deleting it.</summary>
/// <param name="CanGrade">Results may be entered: it has taken place and is not closed.</param>
/// <param name="CanClose">Closing may be tried; it is refused while somebody has no result.</param>
/// <param name="CanRetake">A retake may be tried; it is refused when everybody has passed.</param>
public record AssessmentActionsDto(bool CanGrade, bool CanClose, bool CanReopen, bool CanRetake)
{
    public static readonly AssessmentActionsDto None = new(false, false, false, false);
}

namespace university_schedule_api.Enums;

/// <summary>What an order does with a student; stored by name in <c>ДвижениеСтудентов.Вид</c>.</summary>
public enum StudentMovementType
{
    Enrolled,
    Transferred,
    AcademicLeave,
    ReturnedFromLeave,
    Expelled,
    Reinstated,
    Graduated
}

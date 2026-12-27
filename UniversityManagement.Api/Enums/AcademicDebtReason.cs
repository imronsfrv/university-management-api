namespace UniversityManagement.Api.Enums;

/// <summary>Why a subject is still a debt of the student.</summary>
public enum AcademicDebtReason
{
    /// <summary>The last attempt ended with a 2 or a fail.</summary>
    Failed,

    /// <summary>The student did not come to the last attempt.</summary>
    Absent,

    /// <summary>The semester is over, but there is no result.</summary>
    NotGraded
}

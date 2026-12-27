using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Curricula;

/// <summary>The hours of a subject in one semester; a kind the subject does not have is 0.</summary>
public record CurriculumHours(
    short Lecture,
    short Practice,
    short Seminar,
    short Lab,
    short Consultation,
    short Credit,
    short Exam,
    short Rating,
    short Other,
    short SelfStudy)
{
    /// <summary>The hours of one kind that a teacher can be assigned to.</summary>
    public short Of(LoadType type) => type switch
    {
        LoadType.Lecture => Lecture,
        LoadType.Practice => Practice,
        LoadType.Seminar => Seminar,
        LoadType.Lab => Lab,
        LoadType.Consultation => Consultation,
        LoadType.Credit => Credit,
        LoadType.Exam => Exam,
        LoadType.Rating => Rating,
        LoadType.Other => Other,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };

    /// <summary>All the work of the student on the subject, self-study included.</summary>
    public int Total() =>
        Lecture + Practice + Seminar + Lab + Consultation + Credit + Exam + Rating + Other + SelfStudy;
}

namespace UniversityManagement.Api.Enums;

/// <summary>
/// The kinds of hours of a curriculum item that a teacher is assigned to; stored by name in
/// <c>Дисциплина.ВидНагрузки</c>. Self-study is not among them: nobody teaches it.
/// </summary>
public enum LoadType
{
    Lecture,
    Practice,
    Seminar,
    Lab,
    Consultation,
    Credit,
    Exam,
    Rating,
    Other
}

namespace UniversityManagement.Api.DTOs.Curricula;

public record TeachingLoadHours(
    int Lecture,
    int Practice,
    int Seminar,
    int Lab,
    int Consultation,
    int Credit,
    int Exam,
    int Rating,
    int Other)
{
    public int Total => Lecture + Practice + Seminar + Lab + Consultation + Credit + Exam + Rating + Other;

    public static TeachingLoadHours operator +(TeachingLoadHours a, TeachingLoadHours b) => new(
        a.Lecture + b.Lecture,
        a.Practice + b.Practice,
        a.Seminar + b.Seminar,
        a.Lab + b.Lab,
        a.Consultation + b.Consultation,
        a.Credit + b.Credit,
        a.Exam + b.Exam,
        a.Rating + b.Rating,
        a.Other + b.Other);
}

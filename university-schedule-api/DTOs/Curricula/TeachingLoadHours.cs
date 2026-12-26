namespace university_schedule_api.DTOs.Curricula;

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
}

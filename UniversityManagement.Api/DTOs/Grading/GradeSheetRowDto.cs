namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>A student of the list. All the results are empty until one is given.</summary>
/// <param name="SemesterMarks">
/// Next to an exam, a credit or a coursework: the student's marks in the subject during the semester.
/// They are only a hint and do not change the result.
/// </param>
public record GradeSheetRowDto(
    int StudentId,
    string StudentName,
    byte? Score,
    bool? IsPassed,
    bool IsAbsent,
    IReadOnlyList<SemesterMarkDto> SemesterMarks)
{
    public double? SemesterAverage => SemesterMarks.Average(m => (double?)m.Score) is { } average
        ? Math.Round(average, 2, MidpointRounding.AwayFromZero)
        : null;
}

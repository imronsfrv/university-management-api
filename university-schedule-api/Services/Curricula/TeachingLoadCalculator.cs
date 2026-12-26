using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Enums;

namespace university_schedule_api.Services.Curricula;

public static class TeachingLoadCalculator
{
    /// <summary>
    /// Adds up the hours of one teacher. A lecture to a stream counts once, however many groups
    /// listen; should their curricula differ in hours by now, the largest number counts.
    /// </summary>
    public static TeachingLoadHours Sum(IReadOnlyCollection<AssignedHours> assignments)
    {
        var counted = assignments
            .Where(a => a.Stream is null)
            .Concat(assignments
                .Where(a => a.Stream is not null)
                .GroupBy(a => (a.SemesterId, a.SubjectId, a.Stream))
                .Select(stream => stream.MaxBy(a => a.Hours)!))
            .ToList();

        int Of(LoadType type) => counted.Where(a => a.LoadType == type).Sum(a => a.Hours);

        return new TeachingLoadHours(
            Of(LoadType.Lecture),
            Of(LoadType.Practice),
            Of(LoadType.Seminar),
            Of(LoadType.Lab),
            Of(LoadType.Consultation),
            Of(LoadType.Credit),
            Of(LoadType.Exam),
            Of(LoadType.Rating),
            Of(LoadType.Other));
    }
}

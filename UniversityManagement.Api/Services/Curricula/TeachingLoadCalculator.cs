using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.Services.Curricula;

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

        return ByType(type => counted.Where(a => a.LoadType == type).Sum(a => a.Hours));
    }

    public static TeachingLoadHours ByType(Func<LoadType, int> hoursOf) => new(
        hoursOf(LoadType.Lecture),
        hoursOf(LoadType.Practice),
        hoursOf(LoadType.Seminar),
        hoursOf(LoadType.Lab),
        hoursOf(LoadType.Consultation),
        hoursOf(LoadType.Credit),
        hoursOf(LoadType.Exam),
        hoursOf(LoadType.Rating),
        hoursOf(LoadType.Other));
}

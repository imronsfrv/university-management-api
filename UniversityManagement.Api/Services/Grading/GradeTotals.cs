using UniversityManagement.Api.DTOs.Grading;

namespace UniversityManagement.Api.Services.Grading;

public static class GradeTotals
{
    public static GradeTotalsDto Of(IEnumerable<ResultCount> results)
    {
        var all = results.ToList();
        return new GradeTotalsDto(
            Count(r => r.Score == 5),
            Count(r => r.Score == 4),
            Count(r => r.Score == 3),
            Count(r => r.Score == 2),
            Count(r => r.IsPassed == true),
            Count(r => r.IsPassed == false),
            Count(r => r.IsAbsent));

        int Count(Func<ResultCount, bool> matches) => all.Where(matches).Sum(r => r.Count);
    }
}

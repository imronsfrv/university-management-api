namespace UniversityManagement.Api.DTOs.Grading;

/// <summary>How many results of each kind there are, and what follows from them.</summary>
public record GradeTotalsDto(
    int Excellent, int Good, int Satisfactory, int Unsatisfactory, int Passed, int NotPassed, int Absent)
{
    public int Total => Scored + Passed + NotPassed + Absent;

    /// <summary>The average mark; empty when there are no marks from 2 to 5.</summary>
    public double? Average => Scored == 0
        ? null
        : Round((Excellent * 5 + Good * 4 + Satisfactory * 3 + Unsatisfactory * 2) / (double)Scored, 2);

    /// <summary>The share of results that are a pass, from 0 to 100; an absence is not one.</summary>
    public double? SuccessPercent => Total == 0
        ? null
        : Round((Excellent + Good + Satisfactory + Passed) * 100.0 / Total, 1);

    /// <summary>The share of 4 and 5 among the marks, from 0 to 100.</summary>
    public double? QualityPercent => Scored == 0 ? null : Round((Excellent + Good) * 100.0 / Scored, 1);

    private int Scored => Excellent + Good + Satisfactory + Unsatisfactory;

    private static double Round(double value, int digits) =>
        Math.Round(value, digits, MidpointRounding.AwayFromZero);
}

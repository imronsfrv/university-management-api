namespace UniversityManagement.Api.Services.Reports;

public static class ReportMath
{
    /// <summary>From 0 to 100, with one digit; empty when there is nothing to compare with.</summary>
    public static double? Percent(long part, long whole) => whole == 0
        ? null
        : Math.Round(part * 100.0 / whole, 1, MidpointRounding.AwayFromZero);
}

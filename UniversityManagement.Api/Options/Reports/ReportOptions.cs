namespace UniversityManagement.Api.Options.Reports;

/// <summary>Section Reports.</summary>
public class ReportOptions
{
    public const string Section = "Reports";

    /// <summary>Printed at the top of every document.</summary>
    public string UniversityName { get; set; } = "Университет";

    /// <summary>The academic hours of one held pair: 90 minutes are two hours of 45.</summary>
    public int PairHours { get; set; } = 2;

    /// <summary>The most pairs a classroom can be used for in one day.</summary>
    public int PairsPerDay { get; set; } = 5;

    /// <summary>How many days of a week are working ones, counted from Monday.</summary>
    public int WorkingDays { get; set; } = 6;
}

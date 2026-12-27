namespace UniversityManagement.Api.Options.Audit;

/// <summary>Section Audit.</summary>
public class AuditOptions
{
    public const string Section = "Audit";

    /// <summary>Where "today" and the other days of the filters begin, such as Asia/Dushanbe.</summary>
    public string TimeZone { get; set; } = "UTC";
}

using UniversityManagement.Api.Enums;

namespace UniversityManagement.Api.DTOs.Reports;

/// <summary>The days a report is about: a period around a day, a whole semester, or two dates.</summary>
public class ReportPeriodQuery
{
    public ReportPeriod? Period { get; set; }

    /// <summary>Any day of the <c>Period</c>; without it, today.</summary>
    public DateOnly? Date { get; set; }

    /// <summary>Used when there is no <c>Period</c>.</summary>
    public int? SemesterId { get; set; }

    /// <summary>Used when there is neither a <c>Period</c> nor a <c>SemesterId</c>.</summary>
    public DateOnly? DateFrom { get; set; }

    /// <summary>Inclusive.</summary>
    public DateOnly? DateTo { get; set; }
}

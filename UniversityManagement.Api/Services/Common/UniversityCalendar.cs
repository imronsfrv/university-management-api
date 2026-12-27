using Microsoft.Extensions.Options;
using UniversityManagement.Api.Options.Audit;

namespace UniversityManagement.Api.Services.Common;

/// <summary>"Today" of the university, in the same time zone as the days of the audit log.</summary>
public class UniversityCalendar(TimeProvider time, IOptions<AuditOptions> options)
{
    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo
        .ConvertTime(time.GetUtcNow(), TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZone))
        .DateTime);
}

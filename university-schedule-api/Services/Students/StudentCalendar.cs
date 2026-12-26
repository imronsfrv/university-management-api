using Microsoft.Extensions.Options;
using university_schedule_api.Options.Audit;
using university_schedule_api.Validators.Common;

namespace university_schedule_api.Services.Students;

/// <summary>"Today" of the university, in the same time zone as the days of the audit log.</summary>
public class StudentCalendar(TimeProvider time, IOptions<AuditOptions> options)
{
    /// <summary>An order takes effect as soon as it is entered, so it cannot be dated ahead.</summary>
    public void EnsureNotAhead(DateOnly date)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZone);
        if (date > DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(time.GetUtcNow(), zone).DateTime))
        {
            throw FieldError.For("Date", "Дата приказа не может быть в будущем");
        }
    }
}

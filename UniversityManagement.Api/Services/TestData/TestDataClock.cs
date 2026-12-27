namespace UniversityManagement.Api.Services.TestData;

/// <summary>
/// The time in which the test data is entered: a mark of last year has to be dated last year. It never
/// gets ahead of the real time.
/// </summary>
public class TestDataClock(DateTimeOffset now, TimeZoneInfo zone) : TimeProvider
{
    private static readonly TimeOnly Evening = new(18, 0);

    private DateTimeOffset? _moment;

    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);

    public override DateTimeOffset GetUtcNow() => _moment ?? now;

    public void MoveTo(DateOnly date)
    {
        var evening = date.ToDateTime(Evening);
        var moment = new DateTimeOffset(evening, zone.GetUtcOffset(evening)).ToUniversalTime();
        _moment = moment < now ? moment : now;
    }

    public void ReturnToNow() => _moment = null;
}

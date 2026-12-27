namespace UniversityManagement.Api.Tests.Infrastructure;

/// <summary>Real time that a test can move forward.</summary>
public class TestClock : TimeProvider
{
    private TimeSpan _ahead;

    public void Advance(TimeSpan by) => _ahead += by;

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + _ahead;
}

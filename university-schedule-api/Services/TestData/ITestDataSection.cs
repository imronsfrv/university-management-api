namespace university_schedule_api.Services.TestData;

/// <summary>One part of the test data, such as the structure or the schedule.</summary>
public interface ITestDataSection
{
    Task LoadAsync(CancellationToken cancellationToken);
}

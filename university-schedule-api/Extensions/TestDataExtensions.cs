using university_schedule_api.Options.TestData;
using university_schedule_api.Services.TestData;

namespace university_schedule_api.Extensions;

public static class TestDataExtensions
{
    /// <summary>Optional test records. Register it after the first administrator: they are created in their name.</summary>
    public static IServiceCollection AddTestData(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TestDataOptions>(configuration.GetSection(TestDataOptions.Section));
        services.AddHostedService<TestDataLoader>();

        return services;
    }
}

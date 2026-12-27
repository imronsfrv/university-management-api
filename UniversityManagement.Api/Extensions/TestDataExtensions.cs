using UniversityManagement.Api.Options.TestData;
using UniversityManagement.Api.Services.TestData;

namespace UniversityManagement.Api.Extensions;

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

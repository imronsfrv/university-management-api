using Serilog;

namespace UniversityManagement.Api.Extensions;

public static class LoggingExtensions
{
    public static IServiceCollection AddAppLogging(this IServiceCollection services, IConfiguration configuration) =>
        services.AddSerilog((provider, logger) => logger
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(provider));
}

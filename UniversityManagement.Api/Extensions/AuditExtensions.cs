using UniversityManagement.Api.Options.Audit;
using UniversityManagement.Api.Services.Audit;

namespace UniversityManagement.Api.Extensions;

public static class AuditExtensions
{
    /// <summary>Viewing the audit log; writing it is part of the database setup.</summary>
    public static IServiceCollection AddAuditViewing(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AuditOptions>()
            .Bind(configuration.GetSection(AuditOptions.Section))
            .Validate(
                audit => TimeZoneInfo.TryFindSystemTimeZoneById(audit.TimeZone, out _),
                "Audit:TimeZone is not a known time zone")
            .ValidateOnStart();
        services.AddScoped<IAuditService, AuditService>();

        return services;
    }
}

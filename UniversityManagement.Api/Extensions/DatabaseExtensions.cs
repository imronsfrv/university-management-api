using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.Data.Audit;
using UniversityManagement.Api.Data.Lifecycle;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.CurrentUser;

namespace UniversityManagement.Api.Extensions;

public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<UniversityCalendar>();
        services.AddScoped<EntityLifecycleInterceptor>();
        services.AddScoped<AuditInterceptor>();

        // No connection retries here: the audit interceptor opens its own transaction.
        services.AddDbContext<AppDbContext>((provider, options) => options
            .UseSqlServer(configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException(
                    "Connection string 'Default' is not set. Use: dotnet user-secrets set ConnectionStrings:Default \"...\""))
            .AddAppInterceptors(
                provider.GetRequiredService<EntityLifecycleInterceptor>(),
                provider.GetRequiredService<AuditInterceptor>()));

        return services;
    }
}

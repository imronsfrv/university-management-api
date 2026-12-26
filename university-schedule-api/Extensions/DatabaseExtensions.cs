using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.Data.Audit;
using university_schedule_api.Data.Lifecycle;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.CurrentUser;

namespace university_schedule_api.Extensions;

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

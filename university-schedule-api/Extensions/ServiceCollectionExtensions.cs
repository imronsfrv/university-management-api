using Microsoft.EntityFrameworkCore;
using university_schedule_api.Data;
using university_schedule_api.Data.Audit;
using university_schedule_api.Middleware;
using university_schedule_api.Services.CurrentUser;

namespace university_schedule_api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddScoped<AuditInterceptor>();

        // No connection retries here: the audit interceptor opens its own transaction.
        services.AddDbContext<AppDbContext>((provider, options) => options
            .UseSqlServer(configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException(
                    "Connection string 'Default' is not set. Use: dotnet user-secrets set ConnectionStrings:Default \"...\""))
            .AddInterceptors(provider.GetRequiredService<AuditInterceptor>()));

        return services;
    }

    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.ProblemDetails.Title = ProblemTitles.For(context.ProblemDetails.Status));
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }

    /// <summary>Lets the frontend call the API from the origins listed in Cors:AllowedOrigins.</summary>
    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()));
        return services;
    }
}

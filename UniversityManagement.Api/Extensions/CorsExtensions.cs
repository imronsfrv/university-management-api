namespace UniversityManagement.Api.Extensions;

public static class CorsExtensions
{
    /// <summary>Lets the frontend call the API from the origins listed in Cors:AllowedOrigins.</summary>
    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            // The name of a downloaded file.
            .WithExposedHeaders("Content-Disposition")));
        return services;
    }
}

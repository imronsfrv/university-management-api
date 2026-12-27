using System.Globalization;
using System.Text.Json.Serialization;
using FluentValidation;
using Serilog;
using university_schedule_api.Authorization;
using university_schedule_api.Binding;

namespace university_schedule_api.Extensions;

public static class ApiExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers(options =>
            {
                options.Conventions.Add(new ResourcePermissionsConvention());
                options.ModelBinderProviders.Insert(0, new IsoDateModelBinderProvider());
            })
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.AddApiDocuments();
        services.AddErrorHandling();

        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("ru");
        services.AddValidatorsFromAssemblyContaining<Program>();

        return services;
    }

    public static WebApplication UseApi(this WebApplication app)
    {
        app.UseSerilogRequestLogging();
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        else
        {
            // Not in development: a redirected CORS preflight request fails in the browser.
            app.UseHttpsRedirection();
        }

        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }
}

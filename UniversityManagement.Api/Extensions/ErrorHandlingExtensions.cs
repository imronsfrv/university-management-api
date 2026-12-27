using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Middleware;

namespace UniversityManagement.Api.Extensions;

public static class ErrorHandlingExtensions
{
    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddSingleton<ErrorMessages>();
        services.AddSingleton<ProblemFactory>();
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.HttpContext.RequestServices.GetRequiredService<ProblemFactory>().Complete(context.ProblemDetails));
        services.AddExceptionHandler<GlobalExceptionHandler>();

        // Requests that cannot even be bound: wrong types, broken JSON.
        services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
        {
            var services = context.HttpContext.RequestServices;
            var message = services.GetRequiredService<ErrorMessages>()[ErrorKeys.InvalidValue];
            var problem = services.GetRequiredService<ProblemFactory>().Validation(context.ModelState
                .Where(field => field.Value?.Errors.Count > 0)
                .ToDictionary(field => field.Key, _ => new[] { message }));

            return new ObjectResult(problem)
            {
                StatusCode = problem.Status,
                ContentTypes = { "application/problem+json" }
            };
        });

        return services;
    }
}

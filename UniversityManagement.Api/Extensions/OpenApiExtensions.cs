using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using UniversityManagement.Api.Documentation;

namespace UniversityManagement.Api.Extensions;

public static class OpenApiExtensions
{
    private const string Scheme = "Bearer";

    /// <summary>The OpenAPI document in each language: /openapi/v1.json and /openapi/v1-ru.json.</summary>
    public static IServiceCollection AddApiDocuments(this IServiceCollection services)
    {
        services.AddSingleton<EndpointTexts>();

        // The document is built from these options, not from those of the controllers: without them it would
        // describe the names of enums as numbers.
        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        foreach (var document in DocumentLanguages.Documents)
        {
            services.AddApiDocument(document);
        }

        return services;
    }

    private static void AddApiDocument(this IServiceCollection services, string name) => services.AddOpenApi(name, options =>
    {
        options.AddOperationTransformer<EndpointDescriber>();

        options.AddDocumentTransformer((document, _, _) =>
        {
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            document.Components.SecuritySchemes[Scheme] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            };
            return Task.CompletedTask;
        });

        options.AddOperationTransformer((operation, context, _) =>
        {
            var metadata = context.Description.ActionDescriptor.EndpointMetadata;
            if (metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any())
            {
                operation.Security =
                [
                    new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(Scheme, context.Document)] = [] }
                ];
            }

            return Task.CompletedTask;
        });
    });
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;

namespace UniversityManagement.Api.Documentation;

/// <summary>
/// Says what an endpoint does and who may call it. The second part is read from the attributes that
/// protect the endpoint, so it cannot differ from what is really checked.
/// </summary>
public class EndpointDescriber(EndpointTexts texts) : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor is ControllerActionDescriptor action)
        {
            var language = DocumentLanguages.Of(context.DocumentName);
            operation.Summary = texts.Summary(action.ControllerName, action.ActionName, language);
            operation.Description = Access(action.EndpointMetadata, language);
        }

        return Task.CompletedTask;
    }

    private string Access(IList<object> metadata, string language)
    {
        if (metadata.OfType<IAllowAnonymous>().Any())
        {
            return texts.Access("anonymous", language);
        }

        if (metadata.OfType<RequireAnyPermissionAttribute>().FirstOrDefault() is { } any)
        {
            return Format("any_permission", any.Permissions);
        }

        return metadata.OfType<RequirePermissionAttribute>().FirstOrDefault() is { } required
            ? Format(CanBeLimited(required) ? "scoped_permission" : "permission", [required.Permission])
            : texts.Access("signed_in", language);

        string Format(string key, IEnumerable<string> permissions) =>
            string.Format(texts.Access(key, language), string.Join(", ", permissions.Select(p => $"`{p}`")));
    }

    /// <summary>Both the endpoint and the permission itself allow a faculty or "own" records.</summary>
    private static bool CanBeLimited(RequirePermissionAttribute required) =>
        required.Scoped && PermissionNames.ScopesOf(required.Permission).Count > 1;
}

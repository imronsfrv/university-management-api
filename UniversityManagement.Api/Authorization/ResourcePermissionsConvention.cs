using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Controllers.Common;

namespace UniversityManagement.Api.Authorization;

/// <summary>
/// Protects the actions of the base controllers, and stops the start of the API when any action
/// does not say who may call it.
/// </summary>
public class ResourcePermissionsConvention : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        foreach (var controller in application.Controllers)
        {
            var resource = controller.ControllerType.GetCustomAttribute<ResourcePermissionsAttribute>();
            foreach (var action in controller.Actions)
            {
                Protect(controller, action, resource);
            }
        }
    }

    private static void Protect(ControllerModel controller, ActionModel action, ResourcePermissionsAttribute? resource)
    {
        var owner = action.ActionMethod.GetBaseDefinition().DeclaringType!;
        var definition = owner.IsGenericType ? owner.GetGenericTypeDefinition() : null;
        var reads = definition == typeof(ReadController<,>);

        if (!reads && definition != typeof(CrudController<,,>))
        {
            if (!controller.Attributes.Concat(action.Attributes).Any(a => a is IAuthorizeData or IAllowAnonymous))
            {
                throw Missing(controller, action, "[RequirePermission], [Authorize] or [AllowAnonymous]");
            }

            return;
        }

        var permission = reads ? resource?.Read : resource?.Manage;
        if (resource is null || permission is null && !reads)
        {
            throw Missing(controller, action, "[ResourcePermissions] with read and manage permissions");
        }

        foreach (var selector in action.Selectors)
        {
            selector.EndpointMetadata.Add(permission is null
                ? new AuthorizeAttribute()
                : new RequirePermissionAttribute(permission, resource.Scoped));
        }
    }

    private static InvalidOperationException Missing(ControllerModel controller, ActionModel action, string what) =>
        new($"{controller.ControllerType.Name}.{action.ActionMethod.Name} needs {what}");
}

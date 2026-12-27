namespace UniversityManagement.Api.Attributes;

/// <summary>
/// Permissions of a controller built on ReadController or CrudController: <c>Read</c> for GET,
/// <c>Manage</c> for POST, PUT and DELETE. Every such controller must have it.
/// Information meant for everyone is read with <see cref="AnySignedInUser"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class ResourcePermissionsAttribute(string? read, string? manage = null) : Attribute
{
    /// <summary>As <c>Read</c>: any signed-in user, whatever the permissions.</summary>
    public const string? AnySignedInUser = null;

    public string? Read { get; } = read;
    public string? Manage { get; } = manage;

    /// <summary>See <see cref="RequirePermissionAttribute"/>.</summary>
    public bool Scoped { get; init; }
}

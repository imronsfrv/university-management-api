namespace university_schedule_api.Attributes;

/// <summary>
/// Permissions of a controller built on ReadController or CrudController: <c>Read</c> for GET,
/// <c>Manage</c> for POST, PUT and DELETE. Every such controller must have it.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class ResourcePermissionsAttribute(string read, string? manage = null) : Attribute
{
    public string Read { get; } = read;
    public string? Manage { get; } = manage;

    /// <summary>See <see cref="RequirePermissionAttribute"/>.</summary>
    public bool Scoped { get; init; }
}

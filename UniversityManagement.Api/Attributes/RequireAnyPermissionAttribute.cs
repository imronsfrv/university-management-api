using Microsoft.AspNetCore.Authorization;

namespace UniversityManagement.Api.Attributes;

/// <summary>
/// The endpoint needs at least one of these permissions, and what they cover adds up. The service must
/// limit the records to the faculty or to "own" ones.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireAnyPermissionAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "any-permission:";
    public const char Separator = ',';

    public RequireAnyPermissionAttribute(params string[] permissions)
    {
        Permissions = permissions;
        Policy = PolicyPrefix + string.Join(Separator, permissions);
    }

    public IReadOnlyList<string> Permissions { get; }
}

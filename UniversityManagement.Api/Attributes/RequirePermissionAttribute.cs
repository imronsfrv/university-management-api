using Microsoft.AspNetCore.Authorization;

namespace UniversityManagement.Api.Attributes;

/// <summary>
/// The endpoint needs this permission. Set <c>Scoped</c> only when the service limits the records to
/// the faculty or to "own" ones; otherwise a permission limited that way is not enough.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "permission:";
    public const string ScopedPolicyPrefix = "scoped-permission:";

    public RequirePermissionAttribute(string permission, bool scoped = false)
    {
        Permission = permission;
        Scoped = scoped;
        Policy = (scoped ? ScopedPolicyPrefix : PolicyPrefix) + permission;
    }

    public string Permission { get; }
    public bool Scoped { get; }
}

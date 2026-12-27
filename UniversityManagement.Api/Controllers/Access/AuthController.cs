using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Services.Access.Auth;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Controllers.Access;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController(IAuthService auth, ICurrentAccess current) : ControllerBase
{
    /// <summary>The logged in user, their permissions and menu.</summary>
    [Authorize]
    [HttpGet("me")]
    public ActionResult<CurrentUserResponse> Me()
    {
        var user = current.User!;
        return new CurrentUserResponse(
            user.UserId,
            user.Login,
            user.DisplayName,
            user.TeacherId,
            user.StudentId,
            user.Roles.Select(r => new CurrentRoleDto(r.Name, r.Title, r.FacultyId)).ToList(),
            user.Grants.Where(g => g != PermissionGrant.Everything).Select(g => g.Permission).Distinct().Order(StringComparer.Ordinal)
                .Select(name => (name, access: user.Find(name)!))
                .Select(p => new CurrentPermissionDto(p.name, p.access.All, p.access.FacultyIds, p.access.Own))
                .ToList(),
            Menu.For(user));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request, CancellationToken cancellationToken) =>
        await auth.LoginAsync(request, cancellationToken);

    /// <summary>Exchanges a refresh token for a new pair; the old one stops working.</summary>
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refresh(
        RefreshRequest request, CancellationToken cancellationToken) =>
        await auth.RefreshAsync(request, cancellationToken);

    /// <summary>Anonymous, so that leaving works with an expired access token.</summary>
    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken cancellationToken)
    {
        await auth.LogoutAsync(request, cancellationToken);
        return NoContent();
    }

    /// <summary>Ends all other sessions and returns a new pair for this one.</summary>
    [Authorize]
    [HttpPost("password")]
    public async Task<ActionResult<TokenResponse>> ChangePassword(
        ChangePasswordRequest request, CancellationToken cancellationToken) =>
        await auth.ChangePasswordAsync(request, cancellationToken);
}

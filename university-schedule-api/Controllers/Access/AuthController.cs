using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using university_schedule_api.DTOs.Access;
using university_schedule_api.Services.Access.Auth;

namespace university_schedule_api.Controllers.Access;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController(IAuthService auth) : ControllerBase
{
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

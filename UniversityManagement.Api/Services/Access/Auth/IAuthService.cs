using UniversityManagement.Api.DTOs.Access;

namespace UniversityManagement.Api.Services.Access.Auth;

public interface IAuthService
{
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken);
    Task LogoutAsync(RefreshRequest request, CancellationToken cancellationToken);
    Task<TokenResponse> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken);
}

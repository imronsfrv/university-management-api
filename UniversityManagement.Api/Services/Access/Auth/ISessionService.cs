namespace UniversityManagement.Api.Services.Access.Auth;

public interface ISessionService
{
    /// <summary>Revokes every refresh token of the user. The caller saves.</summary>
    Task EndAllAsync(int userId, CancellationToken cancellationToken);
}

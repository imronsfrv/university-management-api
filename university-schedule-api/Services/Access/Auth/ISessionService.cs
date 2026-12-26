namespace university_schedule_api.Services.Access.Auth;

public interface ISessionService
{
    /// <summary>Revokes every refresh token of the user. The caller saves.</summary>
    Task EndAllAsync(int userId, CancellationToken cancellationToken);
}

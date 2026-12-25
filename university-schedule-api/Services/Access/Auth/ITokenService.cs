using university_schedule_api.DTOs.Access;
using university_schedule_api.Entities.Access;

namespace university_schedule_api.Services.Access.Auth;

public interface ITokenService
{
    /// <summary>A new pair for the user. The caller saves <c>Stored</c>, which holds only a hash.</summary>
    (TokenResponse Response, RefreshToken Stored) Issue(int userId);

    byte[] Hash(string refreshToken);
}

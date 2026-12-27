using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;

namespace UniversityManagement.Api.Services.Access.Auth;

public interface ITokenService
{
    /// <summary>A new pair for the user. The caller saves <c>Stored</c>, which holds only a hash.</summary>
    (TokenResponse Response, RefreshToken Stored) Issue(int userId);

    byte[] Hash(string refreshToken);
}

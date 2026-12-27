using System.Buffers.Text;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Options.Access;

namespace UniversityManagement.Api.Services.Access.Auth;

public class TokenService(IOptions<JwtOptions> jwt, IOptions<AuthOptions> auth, TimeProvider time) : ITokenService
{
    private const int RefreshTokenBytes = 32;

    public (TokenResponse Response, RefreshToken Stored) Issue(int userId)
    {
        var now = time.GetUtcNow().UtcDateTime;
        now = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond));
        var accessExpires = now.AddMinutes(jwt.Value.AccessTokenMinutes);
        var refreshExpires = now.AddDays(auth.Value.RefreshTokenDays);

        // The token says only who the user is; rights are read from the database on every request.
        var accessToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Value.Issuer,
            Audience = jwt.Value.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = accessExpires,
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, userId.ToString())]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Key)), SecurityAlgorithms.HmacSha256)
        });

        var refreshToken = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(RefreshTokenBytes));
        var stored = new RefreshToken
        {
            UserId = userId,
            TokenHash = Hash(refreshToken),
            CreatedAt = now,
            ExpiresAt = refreshExpires
        };

        return (new TokenResponse(accessToken, accessExpires, refreshToken, refreshExpires), stored);
    }

    public byte[] Hash(string refreshToken) => SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
}

namespace UniversityManagement.Api.DTOs.Access;

/// <summary>A short access token and the refresh token that gets the next pair. Times are UTC.</summary>
public record TokenResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);

namespace UniversityManagement.Api.Options.Access;

/// <summary>Section Auth: sessions and protection against password guessing.</summary>
public class AuthOptions
{
    public const string Section = "Auth";

    public int RefreshTokenDays { get; set; } = 7;

    /// <summary>How long an exchanged refresh token is taken once more, in case the answer was lost.</summary>
    public int RefreshRetrySeconds { get; set; } = 10;

    public int MaxFailedLogins { get; set; } = 5;
    public int LockoutMinutes { get; set; } = 15;
}

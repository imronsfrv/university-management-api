namespace university_schedule_api.Options.Access;

/// <summary>Section Auth: sessions and protection against password guessing.</summary>
public class AuthOptions
{
    public const string Section = "Auth";

    public int RefreshTokenDays { get; set; } = 7;
    public int MaxFailedLogins { get; set; } = 5;
    public int LockoutMinutes { get; set; } = 15;
}

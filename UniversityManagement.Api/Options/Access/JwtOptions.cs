namespace UniversityManagement.Api.Options.Access;

/// <summary>Section Jwt. The key is a secret and lives in user secrets.</summary>
public class JwtOptions
{
    public const string Section = "Jwt";
    public const int MinKeyBytes = 32;

    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public int AccessTokenMinutes { get; set; } = 15;
}

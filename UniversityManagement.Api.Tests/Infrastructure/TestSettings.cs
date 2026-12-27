namespace UniversityManagement.Api.Tests.Infrastructure;

public static class TestSettings
{
    public static readonly Dictionary<string, string?> Jwt = new()
    {
        ["Jwt:Key"] = "a-key-that-exists-only-inside-the-tests-0123456789",
        ["Jwt:Issuer"] = "tests",
        ["Jwt:Audience"] = "tests",
        ["Jwt:AccessTokenMinutes"] = "15"
    };
}

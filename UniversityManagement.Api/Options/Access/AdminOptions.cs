namespace UniversityManagement.Api.Options.Access;

/// <summary>Section Admin: the first administrator, created on startup. Lives in user secrets.</summary>
public class AdminOptions
{
    public const string Section = "Admin";

    public string? Login { get; set; }
    public string? Password { get; set; }
}

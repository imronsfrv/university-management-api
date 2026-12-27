namespace UniversityManagement.Api.Options.TestData;

/// <summary>Section TestData: filling an empty database with test records on startup. Off by default.</summary>
public class TestDataOptions
{
    public const string Section = "TestData";

    public bool Enabled { get; set; }

    /// <summary>The password of all the test accounts. A secret, like that of the administrator.</summary>
    public string? Password { get; set; }
}

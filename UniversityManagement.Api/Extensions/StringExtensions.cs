namespace UniversityManagement.Api.Extensions;

public static class StringExtensions
{
    /// <summary>For optional fields: an empty string and spaces mean "not filled in".</summary>
    public static string? TrimToNull(this string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

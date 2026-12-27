namespace UniversityManagement.Api.Documentation;

/// <summary>The API is described in one OpenAPI document per language.</summary>
public static class DocumentLanguages
{
    private static readonly Dictionary<string, string> ByDocument = new() { ["v1"] = "en", ["v1-ru"] = "ru" };

    public static IReadOnlyCollection<string> Documents => ByDocument.Keys;
    public static IReadOnlyCollection<string> All => ByDocument.Values;

    public static string Of(string document) => ByDocument[document];
}

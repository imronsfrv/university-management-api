namespace UniversityManagement.Api.Documentation;

/// <summary>Texts of the OpenAPI documents from Resources/endpoints.yaml.</summary>
public sealed class EndpointTexts
{
    private readonly IConfigurationRoot _texts = new ConfigurationBuilder()
        .AddYamlFile(Path.Combine(AppContext.BaseDirectory, "Resources", "endpoints.yaml"))
        .Build();

    /// <summary>What the endpoint does; null when nothing is written about it.</summary>
    public string? Summary(string controller, string action, string language) =>
        _texts[$"endpoints:{controller}:{action}:{language}"];

    /// <summary>A phrase about who may call an endpoint.</summary>
    public string Access(string key, string language) => _texts[$"access:{key}:{language}"] ?? key;
}

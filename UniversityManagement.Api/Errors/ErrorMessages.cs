namespace UniversityManagement.Api.Errors;

/// <summary>Texts from Resources/errors.yaml: <c>errors["not_auth"]</c>.</summary>
public sealed class ErrorMessages
{
    private readonly IConfigurationRoot _messages = new ConfigurationBuilder()
        .AddYamlFile(Path.Combine(AppContext.BaseDirectory, "Resources", "errors.yaml"))
        .Build();

    /// <summary>A missing text must not break the error response, so the key itself is returned.</summary>
    public string this[string key] => _messages[key] ?? key;
}

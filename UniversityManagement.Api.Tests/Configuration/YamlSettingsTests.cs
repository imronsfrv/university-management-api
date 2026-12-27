using Microsoft.Extensions.Configuration;

namespace UniversityManagement.Api.Tests.Configuration;

/// <summary>The YAML parser is pinned above what the configuration provider was built with.</summary>
public class YamlSettingsTests
{
    [Fact]
    public void Nested_keys_and_lists_are_read()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.yaml");
        File.WriteAllText(path, "Cors:\n  AllowedOrigins:\n    - http://localhost:5173\n");
        try
        {
            var configuration = new ConfigurationBuilder().AddYamlFile(path).Build();

            Assert.Equal("http://localhost:5173", configuration["Cors:AllowedOrigins:0"]);
        }
        finally
        {
            File.Delete(path);
        }
    }
}

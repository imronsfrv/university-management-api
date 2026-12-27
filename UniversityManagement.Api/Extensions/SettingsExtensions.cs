namespace UniversityManagement.Api.Extensions;

public static class SettingsExtensions
{
    /// <summary>
    /// Settings live in YAML. Later sources win: appsettings.yaml, appsettings.{Environment}.yaml,
    /// user secrets, appsettings.Local.yaml, environment variables, command line.
    /// </summary>
    public static WebApplicationBuilder AddYamlSettings(this WebApplicationBuilder builder, string[] args)
    {
        builder.Configuration
            .AddYamlFile("appsettings.yaml", optional: false, reloadOnChange: true)
            .AddYamlFile($"appsettings.{builder.Environment.EnvironmentName}.yaml", optional: true, reloadOnChange: true);

        if (builder.Environment.IsDevelopment())
        {
            builder.Configuration.AddUserSecrets<Program>(optional: true);
        }

        builder.Configuration
            .AddYamlFile("appsettings.Local.yaml", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args);

        return builder;
    }
}

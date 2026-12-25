using System.Text.Json.Serialization;
using Serilog;
using university_schedule_api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Personal settings, ignored by Git. Environment variables and the command line still win.
builder.Configuration
    .AddYamlFile("appsettings.Local.yaml", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddErrorHandling();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddDatabase(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    // Not in development: a redirected CORS preflight request fails in the browser.
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthorization();

app.MapControllers();

app.Run();

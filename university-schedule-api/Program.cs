using university_schedule_api.Extensions;
using university_schedule_api.Services.Access.Auth;

var builder = WebApplication.CreateBuilder(args);
builder.AddYamlSettings(args);

builder.Services.AddAppLogging(builder.Configuration);
builder.Services.AddApi();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddModules(builder.Configuration);
builder.Services.AddHostedService<AdminBootstrapper>();
builder.Services.AddTestData(builder.Configuration);

var app = builder.Build();
app.UseApi();
app.Run();

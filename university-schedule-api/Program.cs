using university_schedule_api.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.AddYamlSettings(args);

builder.Services.AddAppLogging(builder.Configuration);
builder.Services.AddApi();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddDatabase(builder.Configuration);

var app = builder.Build();
app.UseApi();
app.Run();

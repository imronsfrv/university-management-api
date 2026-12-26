using university_schedule_api.Extensions;
using university_schedule_api.Services.Access.Auth;

var builder = WebApplication.CreateBuilder(args);
builder.AddYamlSettings(args);

builder.Services.AddAppLogging(builder.Configuration);
builder.Services.AddApi();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddAuth(builder.Configuration);
builder.Services.AddUserManagement();
builder.Services.AddDictionaries();
builder.Services.AddStructure();
builder.Services.AddStudents();
builder.Services.AddTeachers();
builder.Services.AddCurricula();
builder.Services.AddSchedule();
builder.Services.AddAttendance();
builder.Services.AddGrading();
builder.Services.AddReports(builder.Configuration);
builder.Services.AddInformation();
builder.Services.AddAuditViewing(builder.Configuration);
builder.Services.AddHostedService<AdminBootstrapper>();

var app = builder.Build();
app.UseApi();
app.Run();

using university_schedule_api.Services.Attendances;

namespace university_schedule_api.Extensions;

public static class AttendanceExtensions
{
    public static IServiceCollection AddAttendance(this IServiceCollection services)
    {
        services.AddScoped<AttendanceScope>();
        services.AddScoped<AttendanceRoster>();
        services.AddScoped<AttendanceService>();
        services.AddScoped<AttendanceSheetService>();
        services.AddScoped<AttendanceStatisticsService>();

        return services;
    }
}

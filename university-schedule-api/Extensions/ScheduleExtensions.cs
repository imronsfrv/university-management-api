using university_schedule_api.DTOs.Schedule;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Schedule;

namespace university_schedule_api.Extensions;

public static class ScheduleExtensions
{
    /// <summary>The schedule and the held pairs; the bells belong to the public pages.</summary>
    public static IServiceCollection AddSchedule(this IServiceCollection services)
    {
        services.AddScoped<ScheduleLock>();
        services.AddScoped<ScheduleRules>();
        services.AddScoped<ScheduleConflicts>();
        services.AddScoped<LectureRows>();
        services.AddScoped<ScheduleHandover>();
        services.AddScoped<ICrudService<ScheduleEntryDto, ScheduleEntryQuery, ScheduleEntryRequest>,
            ScheduleEntryService>();
        services.AddScoped<ICrudService<LessonDto, LessonQuery, LessonRequest>, LessonService>();

        return services;
    }
}

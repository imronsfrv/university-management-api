using UniversityManagement.Api.DTOs.Schedule;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Schedule;

namespace UniversityManagement.Api.Extensions;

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

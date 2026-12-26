using university_schedule_api.DTOs.Teachers;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Teachers;

namespace university_schedule_api.Extensions;

public static class TeacherExtensions
{
    /// <summary>Teachers and their documents.</summary>
    public static IServiceCollection AddTeachers(this IServiceCollection services)
    {
        services.AddScoped<TeacherScope>();
        services.AddScoped<ICrudService<TeacherDto, TeacherQuery, TeacherRequest>, TeacherService>();
        services.AddScoped<TeacherDocumentService>();
        services.AddScoped<TeacherDocumentCommandService>();

        return services;
    }
}

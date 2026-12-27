using UniversityManagement.Api.DTOs.Teachers;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Teachers;

namespace UniversityManagement.Api.Extensions;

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

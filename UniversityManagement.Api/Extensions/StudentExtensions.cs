using UniversityManagement.Api.DTOs.Students;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Students;

namespace UniversityManagement.Api.Extensions;

public static class StudentExtensions
{
    /// <summary>Students with their orders, parents, documents, photos and sensitive data.</summary>
    public static IServiceCollection AddStudents(this IServiceCollection services)
    {
        services.AddScoped<StudentScope>();
        services.AddScoped<StudentCalendar>();
        services.AddScoped<ClassRoster>();
        services.AddScoped<StudentService>();
        services.AddScoped<StudentCommandService>();
        services.AddScoped<StudentMovementService>();
        services.AddScoped<StudentMovementCommandService>();
        services.AddScoped<ICrudService<StudentParentDto, StudentParentQuery, StudentParentRequest>,
            StudentParentService>();
        services.AddScoped<StudentDocumentService>();
        services.AddScoped<StudentDocumentCommandService>();
        services.AddScoped<StudentPhotoService>();
        services.AddScoped<StudentSensitiveService>();

        return services;
    }
}

using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Curricula;

namespace UniversityManagement.Api.Extensions;

public static class CurriculumExtensions
{
    /// <summary>Curricula, teaching assignments and the load of teachers.</summary>
    public static IServiceCollection AddCurricula(this IServiceCollection services)
    {
        services.AddScoped<CurriculumScope>();
        services.AddScoped<TeachingAssignmentRules>();
        services.AddScoped<LectureStreams>();
        services.AddScoped<ICrudService<CurriculumDto, CurriculumQuery, CurriculumRequest>, CurriculumService>();
        services.AddScoped<ICrudService<CurriculumItemDto, CurriculumItemQuery, CurriculumItemRequest>,
            CurriculumItemService>();
        services.AddScoped<
            ICrudService<TeachingAssignmentDto, TeachingAssignmentQuery, TeachingAssignmentRequest>,
            TeachingAssignmentService>();
        services.AddScoped<PlannedHours>();
        services.AddScoped<TeachingLoadService>();
        services.AddScoped<SubgroupService>();

        return services;
    }
}

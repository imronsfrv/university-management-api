using university_schedule_api.DTOs.Curricula;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Curricula;

namespace university_schedule_api.Extensions;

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

using university_schedule_api.DTOs.Grading;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Grading;

namespace university_schedule_api.Extensions;

public static class GradingExtensions
{
    /// <summary>Assessments, results, statements, retakes, average marks and debts.</summary>
    public static IServiceCollection AddGrading(this IServiceCollection services)
    {
        services.AddScoped<GradingLock>();
        services.AddScoped<AssessmentScope>();
        services.AddScoped<AssessmentRules>();
        services.AddScoped<AssessmentRoster>();
        services.AddScoped<CourseResults>();
        services.AddScoped<ICrudService<AssessmentDto, AssessmentQuery, AssessmentRequest>, AssessmentService>();
        services.AddScoped<GradeSheetService>();
        services.AddScoped<StatementService>();
        services.AddScoped<GradeService>();
        services.AddScoped<GradeStatisticsService>();
        services.AddScoped<AcademicDebtService>();

        return services;
    }
}

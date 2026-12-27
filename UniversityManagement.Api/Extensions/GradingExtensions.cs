using UniversityManagement.Api.DTOs.Grading;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Grading;

namespace UniversityManagement.Api.Extensions;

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

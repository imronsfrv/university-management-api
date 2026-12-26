using university_schedule_api.DTOs.Common;
using university_schedule_api.DTOs.Curricula;
using university_schedule_api.DTOs.Dictionaries;
using university_schedule_api.Services.Common;
using university_schedule_api.Services.Curricula;
using university_schedule_api.Services.Dictionaries;

namespace university_schedule_api.Extensions;

public static class DictionaryExtensions
{
    /// <summary>Dictionaries and the academic calendar.</summary>
    public static IServiceCollection AddDictionaries(this IServiceCollection services)
    {
        services.AddScoped(typeof(DictionaryService<>));
        services.AddScoped<ICrudService<ControlFormDto, PageRequest, ControlFormRequest>, ControlFormService>();
        services.AddScoped<StudentStatusService>();
        services.AddScoped<LessonTypeService>();
        services.AddScoped<ICrudService<AcademicYearDto, PageRequest, AcademicYearRequest>, AcademicYearService>();
        services.AddScoped<ICrudService<SemesterDto, SemesterQuery, SemesterRequest>, SemesterService>();

        return services;
    }
}

using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Curricula;
using UniversityManagement.Api.DTOs.Dictionaries;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Curricula;
using UniversityManagement.Api.Services.Dictionaries;

namespace UniversityManagement.Api.Extensions;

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

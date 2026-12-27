using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.DTOs.Structure;
using UniversityManagement.Api.Services.Common;
using UniversityManagement.Api.Services.Structure;

namespace UniversityManagement.Api.Extensions;

public static class StructureExtensions
{
    /// <summary>Faculties, departments, specialties, groups, buildings and classrooms.</summary>
    public static IServiceCollection AddStructure(this IServiceCollection services)
    {
        services.AddScoped<FacultyService>();
        services.AddScoped<ICrudService<DepartmentDto, DepartmentQuery, DepartmentRequest>, DepartmentService>();
        services.AddScoped<ICrudService<SpecialtyDto, SpecialtyQuery, SpecialtyRequest>, SpecialtyService>();
        services.AddScoped<ICrudService<GroupDto, GroupQuery, GroupRequest>, GroupService>();
        services.AddScoped<ICrudService<BuildingDto, PageRequest, BuildingRequest>, BuildingService>();
        services.AddScoped<ICrudService<ClassroomDto, ClassroomQuery, ClassroomRequest>, ClassroomService>();

        return services;
    }
}

using university_schedule_api.DTOs.Access;
using university_schedule_api.DTOs.Common;
using university_schedule_api.Services.Access.Permissions;
using university_schedule_api.Services.Access.Roles;
using university_schedule_api.Services.Access.Users;
using university_schedule_api.Services.Common;

namespace university_schedule_api.Extensions;

public static class AccessExtensions
{
    /// <summary>Managing users and roles.</summary>
    public static IServiceCollection AddUserManagement(this IServiceCollection services)
    {
        services.AddScoped<UserPolicy>();
        services.AddScoped<UserRoleService>();
        services.AddScoped<UserPermissionService>();
        services.AddScoped<UserCommandService>();
        services.AddScoped<IReadService<UserDto, UserQuery>, UserService>();
        services.AddScoped<IReadService<RoleDto, PageRequest>, RoleService>();
        services.AddScoped<IReadService<PermissionDto, PageRequest>, PermissionService>();

        return services;
    }
}

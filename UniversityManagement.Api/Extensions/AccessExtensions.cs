using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.DTOs.Common;
using UniversityManagement.Api.Services.Access.Permissions;
using UniversityManagement.Api.Services.Access.Roles;
using UniversityManagement.Api.Services.Access.Users;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Extensions;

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

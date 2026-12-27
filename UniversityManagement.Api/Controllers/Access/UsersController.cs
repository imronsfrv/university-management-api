using Microsoft.AspNetCore.Mvc;
using UniversityManagement.Api.Attributes;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Controllers.Common;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Services.Access.Users;
using UniversityManagement.Api.Services.Common;

namespace UniversityManagement.Api.Controllers.Access;

/// <summary>Creating and updating take different requests, so this is not a CrudController.</summary>
[ResourcePermissions(PermissionNames.UsersRead)]
public class UsersController(
    IReadService<UserDto, UserQuery> service, UserCommandService commands,
    UserRoleService roles,
    UserPermissionService permissions)
    : ReadController<UserDto, UserQuery>(service)
{
    private readonly IReadService<UserDto, UserQuery> _users = service;

    [RequirePermission(PermissionNames.UsersManage)]
    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var id = await commands.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, await _users.GetByIdAsync(id, cancellationToken));
    }

    [RequirePermission(PermissionNames.UsersManage)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserDto>> Update(
        int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        await commands.UpdateAsync(id, request, cancellationToken);
        return await _users.GetByIdAsync(id, cancellationToken);
    }

    [RequirePermission(PermissionNames.UsersManage)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await commands.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [RequirePermission(PermissionNames.UsersManage)]
    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ResetPassword(
        int id, ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        await commands.ResetPasswordAsync(id, request, cancellationToken);
        return NoContent();
    }

    [RequirePermission(PermissionNames.UsersManage)]
    [HttpPost("{id:int}/unlock")]
    public async Task<IActionResult> Unlock(int id, CancellationToken cancellationToken)
    {
        await commands.UnlockAsync(id, cancellationToken);
        return NoContent();
    }

    [RequirePermission(PermissionNames.RolesManage)]
    [HttpPut("{id:int}/roles")]
    public async Task<ActionResult<UserDto>> SetRoles(
        int id, SetRolesRequest request, CancellationToken cancellationToken)
    {
        await roles.SetAsync(id, request, cancellationToken);
        return await _users.GetByIdAsync(id, cancellationToken);
    }

    /// <summary>Personal rights, on top of the rights of the roles.</summary>
    [RequirePermission(PermissionNames.RolesManage)]
    [HttpPut("{id:int}/permissions")]
    public async Task<ActionResult<UserDto>> SetPermissions(
        int id, SetPermissionsRequest request, CancellationToken cancellationToken)
    {
        await permissions.SetAsync(id, request, cancellationToken);
        return await _users.GetByIdAsync(id, cancellationToken);
    }
}

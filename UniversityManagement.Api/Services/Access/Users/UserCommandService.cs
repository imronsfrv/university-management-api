using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Services.Access.Auth;

namespace UniversityManagement.Api.Services.Access.Users;

/// <summary>Creating, changing and deleting users.</summary>
public class UserCommandService(
    AppDbContext db,
    UserPolicy policy,
    UserRoleService roles,
    IPasswordService passwords,
    ISessionService sessions,
    IValidator<CreateUserRequest> createValidator,
    IValidator<UpdateUserRequest> updateValidator,
    IValidator<ResetPasswordRequest> passwordValidator)
{
    public async Task<int> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureLoginFreeAsync(request.Login, null, cancellationToken);

        var user = new User
        {
            Login = request.Login,
            PasswordHash = passwords.Hash(request.Password),
            DisplayName = request.DisplayName,
            TeacherId = request.TeacherId,
            StudentId = request.StudentId
        };
        if (request.Roles is { Count: > 0 })
        {
            policy.EnsureMayGrantRights();
            await roles.ApplyAsync(user, request.Roles, cancellationToken);
        }

        db.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return user.Id;
    }

    public async Task UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var user = await LoadAsync(id, cancellationToken);

        // Disabling yourself would lock you out; a new link would change what "own" means for you.
        if (!request.IsActive || request.TeacherId != user.TeacherId || request.StudentId != user.StudentId)
        {
            policy.EnsureNotSelf(id);
        }

        await EnsureLoginFreeAsync(request.Login, id, cancellationToken);

        user.Login = request.Login;
        user.DisplayName = request.DisplayName;
        user.TeacherId = request.TeacherId;
        user.StudentId = request.StudentId;
        if (user.IsActive && !request.IsActive)
        {
            await sessions.EndAllAsync(id, cancellationToken);
        }

        user.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var user = await LoadAsync(id, cancellationToken);
        policy.EnsureNotSelf(id);

        await sessions.EndAllAsync(id, cancellationToken);
        db.RemoveRange(await db.UserRoles.Where(r => r.UserId == id).ToListAsync(cancellationToken));
        db.RemoveRange(await db.UserPermissions.Where(p => p.UserId == id).ToListAsync(cancellationToken));
        db.Remove(user);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>For a forgotten password: also lifts the lock and ends every session.</summary>
    public async Task ResetPasswordAsync(int id, ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        await passwordValidator.ValidateAndThrowAsync(request, cancellationToken);
        var user = await LoadAsync(id, cancellationToken);
        policy.EnsureNotSelf(id);

        user.PasswordHash = passwords.Hash(request.NewPassword);
        user.FailedLoginCount = 0;
        user.LockedUntil = null;
        await sessions.EndAllAsync(id, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UnlockAsync(int id, CancellationToken cancellationToken)
    {
        var user = await LoadAsync(id, cancellationToken);

        user.FailedLoginCount = 0;
        user.LockedUntil = null;
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>A not deleted user the caller may manage.</summary>
    private async Task<User> LoadAsync(int id, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw AppException.NotFound();
        await policy.EnsureCanManageAsync(id, cancellationToken);
        return user;
    }

    private async Task EnsureLoginFreeAsync(string login, int? ownId, CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(u => u.Login == login && u.Id != ownId, cancellationToken))
        {
            throw AppException.Conflict(ErrorKeys.LoginTaken);
        }
    }
}

using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Errors;
using UniversityManagement.Api.Exceptions;
using UniversityManagement.Api.Options.Access;
using UniversityManagement.Api.Services.CurrentUser;

namespace UniversityManagement.Api.Services.Access.Auth;

/// <summary>
/// Login, refresh and logout. Each locks the row it decides on (UPDLOCK), so that parallel requests
/// cannot guess past the lockout or use one refresh token twice.
/// </summary>
public class AuthService(
    AppDbContext db,
    ITokenService tokens,
    IPasswordService passwords,
    ISessionService sessions,
    ICurrentUser currentUser,
    IOptions<AuthOptions> options,
    TimeProvider time,
    IValidator<LoginRequest> loginValidator,
    IValidator<ChangePasswordRequest> passwordValidator) : IAuthService
{
    // Checked when there is no such user, so that the answer takes as long as for a real one.
    private static readonly string DummyHash = new PasswordService().Hash(Guid.NewGuid().ToString());

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await loginValidator.ValidateAndThrowAsync(request, cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var user = await db.Users
            .FromSql($"SELECT * FROM dbo.Пользователи WITH (UPDLOCK, ROWLOCK) WHERE Логин = {request.Login} AND Удален = 0")
            .FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            passwords.Verify(DummyHash, request.Password);
            throw AppException.Unauthorized(ErrorKeys.InvalidCredentials);
        }

        if (!CheckPassword(user, request.Password))
        {
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            throw AppException.Unauthorized(ErrorKeys.InvalidCredentials);
        }

        // Said only to someone who knows the password.
        if (!user.IsActive)
        {
            throw AppException.Forbidden(ErrorKeys.AccountDisabled);
        }

        currentUser.ActAs(user.Id);
        var (response, stored) = tokens.Issue(user.Id);
        db.Add(stored);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    public async Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var token = await FindTokenAsync(request.RefreshToken, cancellationToken)
            ?? throw AppException.Unauthorized(ErrorKeys.InvalidRefreshToken);
        var now = time.GetUtcNow().UtcDateTime;

        var lost = await LostAnswerAsync(token, now, cancellationToken);

        // A token that was already exchanged comes back: someone has a copy, so every session ends.
        if (token.RevokedAt is not null && token.ReplacedById is not null && lost is null)
        {
            await sessions.EndAllAsync(token.UserId, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            throw AppException.Unauthorized(ErrorKeys.InvalidRefreshToken);
        }

        // The pair nobody received is replaced instead of the token that asked for it.
        var replaced = lost ?? token;
        if (replaced.RevokedAt is not null || token.ExpiresAt <= now || !token.User.IsActive)
        {
            throw AppException.Unauthorized(ErrorKeys.InvalidRefreshToken);
        }

        currentUser.ActAs(token.UserId);
        var (response, stored) = tokens.Issue(token.UserId);
        replaced.RevokedAt = now;
        replaced.ReplacedBy = stored;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    public async Task LogoutAsync(RefreshRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var token = await FindTokenAsync(request.RefreshToken, cancellationToken);
        if (token is { RevokedAt: null })
        {
            currentUser.ActAs(token.UserId);
            token.RevokedAt = time.GetUtcNow().UtcDateTime;
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
    }

    public async Task<TokenResponse> ChangePasswordAsync(
        ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await passwordValidator.ValidateAndThrowAsync(request, cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var user = await db.Users
            .FromSql($"SELECT * FROM dbo.Пользователи WITH (UPDLOCK, ROWLOCK) WHERE Код = {currentUser.UserId}")
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppException.Unauthorized(ErrorKeys.NotAuth);

        // Wrong guesses count here too: a stolen access token must not allow unlimited attempts.
        if (!CheckPassword(user, request.CurrentPassword))
        {
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            throw AppException.BadRequest(ErrorKeys.InvalidCurrentPassword);
        }

        user.PasswordHash = passwords.Hash(request.NewPassword);
        await sessions.EndAllAsync(user.Id, cancellationToken);
        var (response, stored) = tokens.Issue(user.Id);
        db.Add(stored);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    /// <summary>Checks the password and keeps count of wrong ones. The caller saves.</summary>
    private bool CheckPassword(User user, string password)
    {
        var now = time.GetUtcNow().UtcDateTime;
        if (user.LockedUntil > now)
        {
            return false;
        }

        // The lock has run out: counting starts again.
        if (user.LockedUntil is not null)
        {
            user.LockedUntil = null;
            user.FailedLoginCount = 0;
        }

        if (passwords.Verify(user.PasswordHash, password))
        {
            user.FailedLoginCount = 0;
            return true;
        }

        if (++user.FailedLoginCount >= options.Value.MaxFailedLogins)
        {
            user.LockedUntil = now.AddMinutes(options.Value.LockoutMinutes);
        }

        return false;
    }

    /// <summary>
    /// The new token whose answer may not have arrived: the page was closed during the exchange, and the old
    /// token comes again at once. Forgiven once: the new token is revoked as exchanged, so if someone did get
    /// it and uses it later, that is a stolen copy again.
    /// </summary>
    private async Task<RefreshToken?> LostAnswerAsync(
        RefreshToken token, DateTime now, CancellationToken cancellationToken)
    {
        if (token.ReplacedById is null
            || token.RevokedAt is not { } revokedAt
            || now - revokedAt > TimeSpan.FromSeconds(options.Value.RefreshRetrySeconds))
        {
            return null;
        }

        var next = await db.RefreshTokens.FirstAsync(t => t.Id == token.ReplacedById, cancellationToken);
        return next.RevokedAt is null ? next : null;
    }

    private Task<RefreshToken?> FindTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var hash = tokens.Hash(refreshToken);
        return db.RefreshTokens
            .FromSql($"SELECT * FROM dbo.ТокеныОбновления WITH (UPDLOCK, ROWLOCK) WHERE ХешТокена = {hash}")
            .Include(t => t.User)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

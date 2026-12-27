using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Data;
using UniversityManagement.Api.DTOs.Access;
using UniversityManagement.Api.Entities.Access;
using UniversityManagement.Api.Options.Access;
using UniversityManagement.Api.Validators.Access;

namespace UniversityManagement.Api.Services.Access.Auth;

/// <summary>Creates the first SuperAdmin from Admin:Login and Admin:Password, if there is none.</summary>
public class AdminBootstrapper(
    IServiceScopeFactory scopes, IOptions<AdminOptions> options, ILogger<AdminBootstrapper> logger) : IHostedService
{
    private const string DisplayName = "Администратор";

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await EnsureAdminAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The API still starts: the next start tries again.
            logger.LogError(exception, "Could not check for the first administrator");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public async Task EnsureAdminAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await db.Users.AnyAsync(
            u => u.IsActive && u.UserRoles.Any(r => r.Role.Name == RoleNames.SuperAdmin), cancellationToken))
        {
            return;
        }

        var (login, password) = (options.Value.Login, options.Value.Password);
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            logger.LogWarning("There is no administrator. Set Admin:Login and Admin:Password with dotnet user-secrets");
            return;
        }

        // The same rules as for any other new user.
        var check = new CreateUserRequestValidator().Validate(new CreateUserRequest(login, password, DisplayName));
        if (!check.IsValid)
        {
            logger.LogError(
                "Admin:Login or Admin:Password is not acceptable: {Errors}",
                string.Join(" ", check.Errors.Select(e => e.ErrorMessage)));
            return;
        }

        if (await db.Users.AnyAsync(u => u.Login == login, cancellationToken))
        {
            logger.LogWarning("There is no active administrator, but the login {Login} is taken", login);
            return;
        }

        var roleId = await db.Roles.Where(r => r.Name == RoleNames.SuperAdmin).Select(r => r.Id).SingleAsync(cancellationToken);
        var passwords = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        var user = new User { Login = login, DisplayName = DisplayName, PasswordHash = passwords.Hash(password) };
        user.UserRoles.Add(new UserRole { RoleId = roleId });
        db.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("The first administrator {Login} has been created", login);
    }
}

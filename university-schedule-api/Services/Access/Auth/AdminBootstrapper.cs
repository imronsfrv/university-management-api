using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using university_schedule_api.Data;
using university_schedule_api.Entities.Access;
using university_schedule_api.Options.Access;
using university_schedule_api.Validators.Access;

namespace university_schedule_api.Services.Access.Auth;

/// <summary>Creates the first administrator from Admin:Login and Admin:Password, if there is none.</summary>
public class AdminBootstrapper(
    IServiceScopeFactory scopes, IOptions<AdminOptions> options, ILogger<AdminBootstrapper> logger) : IHostedService
{
    private const string AdminRole = "Admin";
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
            u => u.IsActive && u.UserRoles.Any(r => r.Role.Name == AdminRole), cancellationToken))
        {
            return;
        }

        var (login, password) = (options.Value.Login, options.Value.Password);
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
        {
            logger.LogWarning("There is no administrator. Set Admin:Login and Admin:Password with dotnet user-secrets");
            return;
        }

        if (password.Length is < PasswordRules.MinLength or > PasswordRules.MaxLength
            || !password.Any(char.IsLetter) || !password.Any(char.IsDigit) || login.Length > 100)
        {
            logger.LogError(
                "Admin:Password needs {Min}-{Max} characters with letters and digits, Admin:Login at most 100",
                PasswordRules.MinLength, PasswordRules.MaxLength);
            return;
        }

        if (await db.Users.AnyAsync(u => u.Login == login, cancellationToken))
        {
            logger.LogWarning("There is no active administrator, but the login {Login} is taken", login);
            return;
        }

        var roleId = await db.Roles.Where(r => r.Name == AdminRole).Select(r => r.Id).SingleAsync(cancellationToken);
        var passwords = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        var user = new User { Login = login, DisplayName = DisplayName, PasswordHash = passwords.Hash(password) };
        user.UserRoles.Add(new UserRole { RoleId = roleId });
        db.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("The first administrator {Login} has been created", login);
    }
}

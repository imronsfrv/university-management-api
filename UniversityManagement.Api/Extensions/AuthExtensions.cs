using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UniversityManagement.Api.Authorization;
using UniversityManagement.Api.Options.Access;
using UniversityManagement.Api.Services.Access.Auth;
using UniversityManagement.Api.Services.Access.Permissions;

namespace UniversityManagement.Api.Extensions;

public static class AuthExtensions
{
    public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Section))
            .Validate(
                jwt => Encoding.UTF8.GetByteCount(jwt.Key) >= JwtOptions.MinKeyBytes,
                "Jwt:Key is not set or shorter than 32 bytes. Use: dotnet user-secrets set Jwt:Key \"...\"")
            .ValidateOnStart();
        services.Configure<AuthOptions>(configuration.GetSection(AuthOptions.Section));
        services.Configure<AdminOptions>(configuration.GetSection(AdminOptions.Section));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Issuer,
                    ValidAudience = jwt.Value.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Key)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
                bearer.Events = new JwtBearerEvents { OnTokenValidated = LoadAccessAsync };
            });
        services.AddAuthorization();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionHandler>();
        services.AddScoped<IAuthorizationHandler, AnyPermissionHandler>();
        services.AddScoped<ICurrentAccess, CurrentAccess>();
        services.AddScoped<IUserAccessProvider, UserAccessProvider>();

        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }

    /// <summary>A valid token is not enough: the user may have been disabled since it was issued.</summary>
    private static async Task LoadAccessAsync(TokenValidatedContext context)
    {
        var services = context.HttpContext.RequestServices;
        var access = int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? await services.GetRequiredService<IUserAccessProvider>()
                .FindAsync(userId, context.HttpContext.RequestAborted)
            : null;
        if (access is null)
        {
            context.Fail("The user is not active");
            return;
        }

        services.GetRequiredService<ICurrentAccess>().SignIn(access);
    }
}

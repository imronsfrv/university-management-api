using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using university_schedule_api.Options.Access;
using university_schedule_api.Services.Access.Auth;

namespace university_schedule_api.Extensions;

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
            .Configure<IOptions<JwtOptions>>((bearer, jwt) => bearer.TokenValidationParameters = new()
            {
                ValidIssuer = jwt.Value.Issuer,
                ValidAudience = jwt.Value.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Key)),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ClockSkew = TimeSpan.FromSeconds(30)
            });
        services.AddAuthorization();

        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}

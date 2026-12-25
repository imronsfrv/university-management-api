using Microsoft.AspNetCore.Identity;
using university_schedule_api.Entities.Access;

namespace university_schedule_api.Services.Access.Auth;

/// <summary>Salted PBKDF2 from ASP.NET Core; the passwords themselves are never stored.</summary>
public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string hash, string password) =>
        _hasher.VerifyHashedPassword(null!, hash, password) != PasswordVerificationResult.Failed;
}

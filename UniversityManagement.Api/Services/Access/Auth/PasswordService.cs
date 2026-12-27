using BCrypt.Net;

namespace UniversityManagement.Api.Services.Access.Auth;

/// <summary>Salted BCrypt hashes; the passwords themselves are never stored.</summary>
public class PasswordService : IPasswordService
{
    // "Enhanced" hashes the password with SHA-384 first: plain BCrypt ignores everything after 72 bytes,
    // which is only 36 Cyrillic letters.
    public string Hash(string password) => BCrypt.Net.BCrypt.EnhancedHashPassword(password);

    public bool Verify(string hash, string password)
    {
        try
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(password, hash);
        }
        catch (SaltParseException)
        {
            // Not a BCrypt hash: no password fits it, an administrator has to set a new one.
            return false;
        }
    }
}

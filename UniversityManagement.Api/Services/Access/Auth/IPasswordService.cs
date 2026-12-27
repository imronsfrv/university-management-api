namespace UniversityManagement.Api.Services.Access.Auth;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string hash, string password);
}

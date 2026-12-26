namespace university_schedule_api.Services.Access.Auth;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string hash, string password);
}

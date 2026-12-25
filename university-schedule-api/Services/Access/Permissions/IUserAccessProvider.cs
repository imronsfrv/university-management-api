namespace university_schedule_api.Services.Access.Permissions;

public interface IUserAccessProvider
{
    /// <summary>Null when the user does not exist, is deleted or is disabled.</summary>
    Task<UserAccess?> FindAsync(int userId, CancellationToken cancellationToken);
}

namespace UniversityManagement.Api.Services.CurrentUser;

/// <summary>Who is calling the API; both values are null outside of a request.</summary>
public interface ICurrentUser
{
    int? UserId { get; }
    string? IpAddress { get; }

    /// <summary>For requests that carry no access token but prove who they are another way: login, refresh.</summary>
    void ActAs(int userId);
}

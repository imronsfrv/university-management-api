namespace university_schedule_api.Services;

/// <summary>Who is calling the API; both values are null outside of a request.</summary>
public interface ICurrentUser
{
    int? UserId { get; }
    string? IpAddress { get; }
}

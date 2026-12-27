using System.Security.Claims;

namespace UniversityManagement.Api.Services.CurrentUser;

public class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private int? _actingUserId;

    public void ActAs(int userId) => _actingUserId = userId;

    public int? UserId =>
        _actingUserId ?? (int.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null);

    public string? IpAddress
    {
        get
        {
            var address = accessor.HttpContext?.Connection.RemoteIpAddress;
            return address is { IsIPv4MappedToIPv6: true } ? address.MapToIPv4().ToString() : address?.ToString();
        }
    }
}

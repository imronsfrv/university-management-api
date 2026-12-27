using Microsoft.EntityFrameworkCore;
using UniversityManagement.Api.Data;

namespace UniversityManagement.Api.Services.Access.Auth;

public class SessionService(AppDbContext db, TimeProvider time) : ISessionService
{
    public async Task EndAllAsync(int userId, CancellationToken cancellationToken)
    {
        // Loaded and changed one by one, so that the audit log sees it.
        var tokens = await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(cancellationToken);
        var now = time.GetUtcNow().UtcDateTime;
        foreach (var token in tokens)
        {
            token.RevokedAt = now;
        }
    }
}

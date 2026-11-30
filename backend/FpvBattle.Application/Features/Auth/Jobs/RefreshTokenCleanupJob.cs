using FpvBattle.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FpvBattle.Application.Features.Auth.Jobs;

/// <summary>
/// Refresh tokens rotate on every use, so each signed-in user leaves a new revoked row about every 15 minutes.
/// Expired and revoked tokens can never be used again, so they are deleted.
/// </summary>
public class RefreshTokenCleanupJob
{
    private static readonly ILogger Log = Serilog.Log.ForContext<RefreshTokenCleanupJob>();

    private readonly IApplicationDbContext _db;

    public RefreshTokenCleanupJob(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task ExecuteAsync(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var deleted = await _db.RefreshTokens
            .Where(t => t.RevokedOn != null || t.ExpiresOn <= now)
            .ExecuteDeleteAsync(ct);

        if (deleted > 0)
            Log.Information("Deleted {Count} revoked or expired refresh tokens", deleted);
    }
}

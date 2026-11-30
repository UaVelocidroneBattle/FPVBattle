using FluentAssertions;
using FpvBattle.Application.Features.Auth.Jobs;
using FpvBattle.Domain;

namespace FpvBattle.Tests;

public class RefreshTokenCleanupJobTests : TeamsTestBase
{
    [Fact]
    public async Task ExecuteAsync_ShouldDeleteOnlyRevokedAndExpiredTokens()
    {
        var user = AddUser("jack");
        var now = DateTime.UtcNow;
        AddToken(user, "active", expiresOn: now.AddDays(30));
        AddToken(user, "revoked", expiresOn: now.AddDays(30), revokedOn: now.AddMinutes(-1));
        AddToken(user, "expired", expiresOn: now.AddMinutes(-1));

        await new RefreshTokenCleanupJob(_db).ExecuteAsync(CancellationToken.None);

        _db.Set<RefreshToken>().Select(t => t.TokenHash).Should().BeEquivalentTo(["active"]);
    }

    private void AddToken(ApplicationUser user, string hash, DateTime expiresOn, DateTime? revokedOn = null)
    {
        _db.Set<RefreshToken>().Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hash,
            CreatedOn = DateTime.UtcNow.AddDays(-1),
            ExpiresOn = expiresOn,
            RevokedOn = revokedOn
        });
        _db.SaveChanges();
    }
}

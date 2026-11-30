using FpvBattle.Application.Jobs;
using Hangfire;

namespace FpvBattle.Application.Features.Auth.Jobs;

public class AuthJobRegistrar : IJobRegistrar
{
    public void RegisterJobs()
    {
        RecurringJob.AddOrUpdate<RefreshTokenCleanupJob>("Cleanup used refresh tokens", x => x.ExecuteAsync(CancellationToken.None), "45 4 * * *");
    }
}

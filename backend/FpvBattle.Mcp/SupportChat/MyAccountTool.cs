using System.ComponentModel;
using FpvBattle.Application.Features.Patreon;
using FpvBattle.Application.Features.Tracks.Scheduling;
using FpvBattle.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FpvBattle.Mcp.SupportChat;

// Chat only: it answers for the signed-in user, so it must never be exposed at /mcp.
public class MyAccountTool
{
    private readonly IApplicationDbContext _db;
    private readonly PatronQuotaPolicy _quotaPolicy;
    private readonly TrackSchedulingService _scheduling;
    private readonly TrackSchedulingOptions _schedulingOptions;
    private readonly string _userId;

    public MyAccountTool(
        IApplicationDbContext db,
        PatronQuotaPolicy quotaPolicy,
        TrackSchedulingService scheduling,
        IOptions<TrackSchedulingOptions> schedulingOptions,
        string userId)
    {
        _db = db;
        _quotaPolicy = quotaPolicy;
        _scheduling = scheduling;
        _schedulingOptions = schedulingOptions.Value;
        _userId = userId;
    }

    [Description("Get the account of the user you are talking to: their linked pilot, a pending pilot claim, their team, Patreon tier, track scheduling quota and scheduled tracks still waiting in the queue.")]
    public async Task<MyAccountDto> GetMyAccount(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var user = await _db.Users.SingleAsync(u => u.Id == _userId, ct);

        var pendingClaim = await _db.PilotClaims
            .Where(claim => claim.UserId == _userId && claim.ExpiresOn > now)
            .Select(claim => new PendingClaimDto(claim.PilotName, claim.ExpiresOn))
            .FirstOrDefaultAsync(ct);

        var team = await _db.TeamMembers
            .Where(member => member.UserId == _userId)
            .Select(member => member.Team.Name)
            .FirstOrDefaultAsync(ct);

        var patron = user.PilotId is { } pilotId
            ? await _db.PatreonSupporters.ForPilot(pilotId)
                .OrderByDescending(supporter => supporter.Amount)
                .FirstOrDefaultAsync(ct)
            : null;

        var quota = await _quotaPolicy.GetQuotaAsync(user, now);

        var waitingTracks = (await _scheduling.GetQueuePlacesAsync(_userId))
            .Select(place => new WaitingTrackDto(
                place.QueuedTrack.Track.Name,
                place.QueuedTrack.Track.Scene.Name,
                place.QueuedTrack.CupId,
                place.QueuedTrack.Quad?.Name,
                place.Position))
            .ToList();

        return new MyAccountDto(
            user.Pilot?.Name,
            pendingClaim,
            team,
            patron is null ? null : new PatronDto(patron.TierName, patron.IsPaying),
            new MyTrackSchedulingDto(
                quota.MonthlyLimit,
                quota.UsedThisMonth,
                _schedulingOptions.Enabled ? PatronQuotaPolicy.DescribeBlocker(quota) : TrackSchedulingMessages.SwitchedOff,
                waitingTracks),
            DateOnly.FromDateTime(user.CreatedOn));
    }
}

public sealed record MyAccountDto(
    string? Pilot,
    PendingClaimDto? PendingClaim,
    string? Team,
    PatronDto? Patron,
    MyTrackSchedulingDto TrackScheduling,
    DateOnly AccountCreatedOn);

public sealed record PendingClaimDto(string PilotName, DateTime ExpiresOn);

public sealed record PatronDto(string? Tier, bool IsPaying);

public sealed record MyTrackSchedulingDto(
    int MonthlyLimit,
    int UsedThisMonth,
    string? CannotScheduleBecause,
    IReadOnlyList<WaitingTrackDto> WaitingTracks);

public sealed record WaitingTrackDto(string Track, string Scene, string CupId, string? Quad, int PlaceInQueue);

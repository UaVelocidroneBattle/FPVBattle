using FpvBattle.Application.Features.Cups;
using FpvBattle.Application.Features.Leagues;
using FpvBattle.Application.Persistence;
using FpvBattle.Application.Persistence.Queries;
using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FpvBattle.Application.Services;

public interface ILeaderboardCalculator
{
    List<CompetitionResults> GetLeaderboard(Competition competition);
    List<LeagueLeaderboard> GetLeagueLeaderboard(Competition competition);
    Task<List<LeagueSeasonLeaderboard>> GetSeasonLeaderboardAsync(string cupId, DateTime from, DateTime to);
}

public class LeaderboardCalculator : ILeaderboardCalculator
{
    private readonly IApplicationDbContext _db;
    private readonly ICupService _cupService;
    private readonly PointsCalculator _pointsCalculator;
    private readonly PaceRatingSettings _settings;

    public LeaderboardCalculator(
        IApplicationDbContext db,
        ICupService cupService,
        PointsCalculator pointsCalculator,
        IOptions<PaceRatingSettings> settings)
    {
        _db = db;
        _cupService = cupService;
        _pointsCalculator = pointsCalculator;
        _settings = settings.Value;
    }

    /// <summary>
    /// Returns flat competition results. When leagues are enabled, pilots are ranked within their league group.
    /// </summary>
    public List<CompetitionResults> GetLeaderboard(Competition competition)
    {
        var leaguesEnabled = _cupService.GetCupOptions(competition.CupId).Leagues.Enabled;

        var bestDeltas = competition.TimeDeltas
            .GroupBy(d => d.PilotId)
            .Select(d => SelectBestDelta(d, competition.QuadOfTheDay))
            .OrderBy(d => d.TrackTime)
            .ToList();

        if (!leaguesEnabled)
            return RankFlat(bestDeltas, competition.QuadOfTheDay);

        return bestDeltas
            .GroupBy(d => d.Pilot.GetCurrentLeague(competition.CupId, competition.StartedOn))
            .SelectMany(leagueGroup => RankFlat(leagueGroup.ToList(), competition.QuadOfTheDay))
            .ToList();
    }

    /// <summary>
    /// Sets each result's gap to the reference time, which is based on the fastest quad-of-the-day
    /// times only (when a quad of the day is set) so a fast time on a different quad can't skew it.
    /// </summary>
    private void ApplyGapToLeader(List<CompetitionResults> results, QuadModel? quadOfTheDay)
    {
        var referenceTimes = results.ForQuadOfTheDay(quadOfTheDay).Select(r => r.TrackTime);

        var referenceTime = ReferenceTimeCalculator.GetTopPilotsAverageTime(
            referenceTimes, _settings.TopPilotsForReference, minimumCount: _settings.TopPilotsForReference);

        foreach (var result in results)
            result.GapToLeaderPercent = referenceTime is null
                ? null
                : ReferenceTimeCalculator.GapPercent(result.TrackTime, referenceTime.Value);
    }

    private static TrackTimeDelta SelectBestDelta(IGrouping<int, TrackTimeDelta> pilotDeltas, QuadModel? quadOfTheDay)
    {
        var fastest = pilotDeltas.MinBy(x => x.TrackTime)!;

        if (quadOfTheDay is null)
            return fastest;

        return pilotDeltas
            .Where(x => string.Equals(x.ModelName, quadOfTheDay.Name, StringComparison.OrdinalIgnoreCase))
            .MinBy(x => x.TrackTime) ?? fastest;
    }

    /// <summary>
    /// Ranks pilots by absolute finish time, but spreads points based on rank among pilots who
    /// flew the quad of the day (if any). Pilots who didn't fly it always score 1 point, so a
    /// non-QOD pilot finishing ahead of QOD pilots can no longer take a higher-value points slot.
    /// </summary>
    private List<CompetitionResults> RankFlat(List<TrackTimeDelta> deltas, QuadModel? quadOfTheDay)
    {
        var qodPosition = 0;

        return deltas
            .Select((x, i) =>
            {
                var usedQuadOfTheDay = quadOfTheDay is null ||
                    string.Equals(x.ModelName, quadOfTheDay.Name, StringComparison.OrdinalIgnoreCase);

                var points = usedQuadOfTheDay
                    ? _pointsCalculator.PointsByPosition(++qodPosition)
                    : 1;

                return new CompetitionResults
                {
                    CompetitionId = x.CompetitionId,
                    PilotId = x.PilotId,
                    Pilot = x.Pilot,
                    TrackTime = x.TrackTime,
                    LocalRank = i + 1,
                    GlobalRank = x.Rank,
                    Points = points,
                    ModelName = x.ModelName
                };
            })
            .ToList();
    }

    /// <summary>
    /// Returns the leaderboard grouped by league, with groups ordered according to <see cref="LeagueDescriptor.Order"/> from settings.
    /// </summary>
    public List<LeagueLeaderboard> GetLeagueLeaderboard(Competition competition)
    {
        var cupOptions = _cupService.GetCupOptions(competition.CupId);
        var leagueOrder = cupOptions.Leagues.Definitions.ToDictionary(d => d.Name, d => d.Order);
        var leaderboard = competition.CompetitionResults is { Count: > 0 }
            ? competition.CompetitionResults
            : GetLeaderboard(competition);

        ApplyGapToLeader(leaderboard, competition.QuadOfTheDay);

        var othersName = cupOptions.Leagues.OthersName;

        var result = leaderboard
            .GroupBy(r => r.Pilot.GetCurrentLeague(competition.CupId, competition.StartedOn))
            .Select(g => new LeagueLeaderboard
            {
                League = g.Key ?? othersName,
                Results = g.OrderBy(r => r.LocalRank).ToList()
            })
            .ToDictionary(l => l.League);

        foreach (var name in cupOptions.Leagues.GetAllLeagueNames().Where(n => !result.ContainsKey(n)))
            result[name] = new LeagueLeaderboard { League = name, Results = [] };

        return result.Values
            .OrderBy(l => leagueOrder.TryGetValue(l.League, out var order) ? order : int.MaxValue)
            .ToList();
    }

    /// <summary>
    /// Returns season leaderboard for the given cup and date range, grouped by league and ordered according to <see cref="LeagueDescriptor.Order"/> from settings.
    /// </summary>
    public async Task<List<LeagueSeasonLeaderboard>> GetSeasonLeaderboardAsync(string cupId, DateTime from, DateTime to)
    {
        var cupOptions = _cupService.GetCupOptions(cupId);
        var leaguesEnabled = cupOptions.Leagues.Enabled;
        var leagueOrder = cupOptions.Leagues.Definitions.ToDictionary(d => d.Name, d => d.Order);

        var pointsByPilot = await _db.Competitions.Where(comp => comp.StartedOn >= from && comp.StartedOn <= to)
            .ForCup(cupId)
            .NotCancelled()
            .SelectMany(comp => comp.CompetitionResults)
            .GroupBy(result => result.PilotId)
            .Select(group => new { PilotId = group.Key, Points = group.Sum(r => r.Points) })
            .ToDictionaryAsync(p => p.PilotId, p => p.Points);

        var pilotIds = pointsByPilot.Keys.ToList();

        var pilots = await _db.Pilots
            .Where(pilot => pilotIds.Contains(pilot.Id))
            .Select(pilot => new { pilot.Id, pilot.Name, pilot.Country })
            .ToListAsync();

        var leagueByPilot = leaguesEnabled
            ? await GetSeasonStartLeaguesAsync(cupId, from, pilotIds)
            : [];

        var pilotResults = pilots.OrderBy(pilot => pilot.Id).Select(pilot => new
        {
            PlayerName = pilot.Name,
            Points = pointsByPilot[pilot.Id],
            pilot.Country,
            League = leagueByPilot.GetValueOrDefault(pilot.Id)
        });

        var othersName = cupOptions.Leagues.OthersName;

        var result = pilotResults
            .GroupBy(r => r.League)
            .Select(g => new LeagueSeasonLeaderboard
            {
                League = g.Key ?? othersName,
                Results = g
                    .OrderByDescending(r => r.Points)
                    .Select((r, i) => new SeasonResult
                    {
                        PlayerName = r.PlayerName,
                        Points = r.Points,
                        Country = r.Country,
                        Rank = i + 1
                    })
                    .ToList()
            })
            .ToDictionary(l => l.League!);

        foreach (var name in cupOptions.Leagues.GetAllLeagueNames().Where(n => !result.ContainsKey(n)))
            result[name] = new LeagueSeasonLeaderboard { League = name, Results = [] };

        return result.Values
            .OrderBy(l => l.League is not null && leagueOrder.TryGetValue(l.League, out var order) ? order : int.MaxValue)
            .ToList();
    }

    private async Task<Dictionary<int, string?>> GetSeasonStartLeaguesAsync(string cupId, DateTime seasonStart, List<int> pilotIds)
    {
        var dayAfterSeasonStart = seasonStart.Date.AddDays(1);

        var records = await _db.PilotLeagues
            .Where(l => l.CupId == cupId && l.Date < dayAfterSeasonStart && pilotIds.Contains(l.PilotId))
            .Select(l => new { l.PilotId, l.Date, l.League })
            .ToListAsync();

        return records
            .GroupBy(l => l.PilotId)
            .ToDictionary(g => g.Key, g => g.MaxBy(l => l.Date)!.League);
    }
}

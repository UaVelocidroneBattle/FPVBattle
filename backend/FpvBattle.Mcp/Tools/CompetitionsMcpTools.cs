using System.ComponentModel;
using System.Globalization;
using FpvBattle.Application.Features.Cups;
using FpvBattle.Application.Helpers;
using FpvBattle.Application.Persistence;
using FpvBattle.Application.Persistence.Queries;
using FpvBattle.Application.Services;
using FpvBattle.Domain;
using FpvBattle.Mcp.Dto;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using Serilog;

namespace FpvBattle.Mcp.Tools;

[McpServerToolType]
public class CompetitionsMcpTools
{
    private const string CupIdDescription = "Cup unique id, e.g. 'open-class' or 'whoop-class'";
    private const string TopDescription = "How many leading rows to return, 1 to 50";
    private const string PilotNameDescription = "Optional pilot name (case sensitive) to also return that pilot's row";
    private const int MaxTop = 50;

    private static readonly ILogger Log = Serilog.Log.ForContext<CompetitionsMcpTools>();
    private readonly ICupService _cupService;
    private readonly IApplicationDbContext _db;
    private readonly ILeaderboardCalculator _leaderboardCalculator;

    public CompetitionsMcpTools(
        IApplicationDbContext db,
        ICupService cupService,
        ILeaderboardCalculator leaderboardCalculator)
    {
        _db = db;
        _cupService = cupService;
        _leaderboardCalculator = leaderboardCalculator;
    }

    [McpServerTool]
    [Description("Get all enabled cup IDs configured in the system")]
    public IEnumerable<string> GetCupIds() => _cupService.GetEnabledCupIds().ToList();

    [McpServerTool]
    [Description("Get the competition running right now in each cup: track, scene, closing time, quad of the day, how many pilots have flown and when the last new or improved time was registered. Times are UTC.")]
    public async Task<List<CompetitionDto>> GetCurrentCompetitions()
    {
        var cupIds = _cupService.GetEnabledCupIds().ToList();

        return await ToDtosAsync(_db.Competitions.Active().Where(comp => cupIds.Contains(comp.CupId)));
    }

    [McpServerTool]
    [Description("Get a cup's competition by the UTC date it started. A competition day starts at 00:03 UTC and closes at 00:01 UTC the next day. Returns track, scene, state (Started/Closed), closing time, quad of the day and how many pilots flew.")]
    public async Task<CompetitionDto> GetCompetition(
        [Description(CupIdDescription)] string cupId,
        [Description("UTC date the competition started")] DateTime startDate)
    {
        EnsureCupExists(cupId);
        Log.Information("Getting competition for cup {CupId} on {Date}", cupId, startDate);

        var competitions = await ToDtosAsync(_db.Competitions.NotCancelled().ForCup(cupId).OnDate(startDate));

        return competitions.FirstOrDefault() ?? throw NoCompetition(cupId, startDate);
    }

    [McpServerTool]
    [Description("Get a day's leaderboard by the UTC date the competition started. Ranks and points are within the pilot's league. League is null in a cup without leagues, where everyone is on one leaderboard. Times are the total of the three-lap race, points are final once the competition is closed. GapToDaysTop3Percent compares a time with the average of the day's three fastest pilots across all leagues, not with the league's leader. On a Quad of the Day only pilots who flew that quad set that average. It is null when fewer than three did.")]
    public async Task<LeaderboardDto<DayLeaderboardRowDto>> GetLeaderboardForCompetition(
        [Description(CupIdDescription)] string cupId,
        [Description("UTC date the competition started")] DateTime startDate,
        [Description(PilotNameDescription)] string? pilotName = null,
        [Description(TopDescription)] int top = 10)
    {
        EnsureCupExists(cupId);
        Log.Information("Getting leaderboard for cup {CupId} on {Date}", cupId, startDate);

        var competition = await _db.Competitions
            .WithLeaderboardData()
            .AsSplitQuery()
            .NotCancelled()
            .ForCup(cupId)
            .OnDate(startDate)
            .NewestFirst()
            .FirstOrDefaultAsync() ?? throw NoCompetition(cupId, startDate);

        var hasLeagues = HasLeagues(cupId);

        var rows = _leaderboardCalculator.GetLeagueLeaderboard(competition)
            .SelectMany(league => league.Results.Select(result => new DayLeaderboardRowDto(
                result.LocalRank,
                result.Pilot.Name,
                hasLeagues ? league.League : null,
                TrackTimeConverter.ToLapTime(result.TrackTime),
                result.Points,
                result.ModelName,
                result.GapToLeaderPercent,
                result.GlobalRank)))
            .ToList();

        return ToLeaderboard(rows, top, pilotName, row => row.Pilot);
    }

    [McpServerTool]
    [Description("Get a cup's season standings. A season is one calendar month (UTC). Rank is within the pilot's league at the start of the season. League is null in a cup without leagues, where everyone is on one leaderboard.")]
    public async Task<LeaderboardDto<SeasonLeaderboardRowDto>> GetSeasonLeaderboard(
        [Description(CupIdDescription)] string cupId,
        [Description("Season month as yyyy-MM, e.g. '2026-12'")] string month,
        [Description(PilotNameDescription)] string? pilotName = null,
        [Description(TopDescription)] int top = 10)
    {
        EnsureCupExists(cupId);

        if (!DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var seasonStart))
            throw new McpException($"'{month}' is not a month in yyyy-MM format");

        Log.Information("Getting season leaderboard for cup {CupId}, {Month}", cupId, month);

        var seasonEnd = seasonStart.AddMonths(1).AddTicks(-1);
        var leagues = await _leaderboardCalculator.GetSeasonLeaderboardAsync(cupId, seasonStart, seasonEnd);

        var hasLeagues = HasLeagues(cupId);

        var rows = leagues
            .SelectMany(league => league.Results.Select(result => new SeasonLeaderboardRowDto(
                result.Rank,
                result.PlayerName,
                hasLeagues ? league.League : null,
                result.Points,
                result.Country)))
            .ToList();

        return ToLeaderboard(rows, top, pilotName, row => row.Pilot);
    }

    private async Task<List<CompetitionDto>> ToDtosAsync(IQueryable<Competition> competitions)
    {
        var rows = await competitions
            .Select(comp => new
            {
                comp.CupId,
                comp.State,
                comp.StartedOn,
                Track = comp.Track.Name,
                Scene = comp.Track.Scene.Name,
                QuadOfTheDay = comp.QuadOfTheDay != null ? comp.QuadOfTheDay.Name : null,
                PilotsFlown = comp.TimeDeltas.Select(delta => delta.PilotId).Distinct().Count(),
                LastTimeRegisteredAt = comp.TimeDeltas.Max(delta => (DateTime?)delta.Date)
            })
            .ToListAsync();

        return rows
            .Select(comp => new CompetitionDto(
                comp.CupId,
                comp.State.ToString(),
                comp.StartedOn,
                _cupService.GetCupOptions(comp.CupId).Schedule.GetClosingTime(comp.StartedOn),
                comp.Track,
                comp.Scene,
                comp.QuadOfTheDay,
                comp.PilotsFlown,
                comp.LastTimeRegisteredAt))
            .ToList();
    }

    private static LeaderboardDto<TRow> ToLeaderboard<TRow>(
        IReadOnlyList<TRow> rows, int top, string? pilotName, Func<TRow, string> pilotOf) where TRow : class
    {
        var requestedPilot = string.IsNullOrWhiteSpace(pilotName)
            ? null
            : rows.FirstOrDefault(row => string.Equals(pilotOf(row), pilotName.Trim(), StringComparison.Ordinal));

        return new LeaderboardDto<TRow>(rows.Count, requestedPilot, rows.Take(Math.Clamp(top, 1, MaxTop)).ToList());
    }

    // The calculator groups everyone under "Others" in a cup without leagues, which reads like a league's name.
    private bool HasLeagues(string cupId) => _cupService.GetCupOptions(cupId).Leagues.Enabled;

    private void EnsureCupExists(string cupId)
    {
        if (!_cupService.CupExists(cupId))
            throw new McpException($"There is no cup '{cupId}'. Cups: {string.Join(", ", _cupService.GetEnabledCupIds())}");
    }

    private static McpException NoCompetition(string cupId, DateTime date) =>
        new($"No competition ran in cup '{cupId}' on {date:yyyy-MM-dd}");
}

using System.ComponentModel;
using FpvBattle.Application.Persistence;
using FpvBattle.Application.Persistence.Queries;
using FpvBattle.Application.Services.Pilots;
using FpvBattle.Domain;
using FpvBattle.Mcp.Dto;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using Serilog;

namespace FpvBattle.Mcp.Tools;

[McpServerToolType]
public class PilotsMcpTools
{
    private const string PilotNameDescription = "Exact pilot name. Names are case sensitive: use FindPilot when unsure";
    private const int MaxMatches = 5;
    private const int RecentFreeziesShown = 10;
    private const int RecentDaysShown = 7;

    private static readonly ILogger Log = Serilog.Log.ForContext<PilotsMcpTools>();
    private readonly IApplicationDbContext _db;
    private readonly IPilotProfileService _pilotProfileService;

    public PilotsMcpTools(IApplicationDbContext db, IPilotProfileService pilotProfileService)
    {
        _db = db;
        _pilotProfileService = pilotProfileService;
    }

    [McpServerTool]
    [Description("Find pilots by a part of their name, ignoring case. Returns at most 5 pilots, an exact match first, then the most recently active. Use it before other pilot tools when the exact spelling is unknown.")]
    public async Task<List<PilotMatchDto>> FindPilot([Description("Full name or a part of it")] string name)
    {
        var fragment = name.Trim();

        if (fragment.Length == 0)
            throw new McpException("Give at least one character of the pilot's name");

        Log.Information("Finding pilots matching {Fragment}", fragment);

        var exactMatch = await _db.Pilots.FindByNameAsync(fragment);
        var exactMatchId = exactMatch?.Id;

        var similar = await _db.Pilots
            .NameContainsIgnoringCase(fragment)
            .Where(pilot => pilot.Id != exactMatchId)
            .OrderByDescending(pilot => pilot.LastRaceDate)
            .Take(MaxMatches)
            .ToListAsync();

        return (exactMatch is null ? similar : similar.Prepend(exactMatch))
            .Take(MaxMatches)
            .Select(pilot => new PilotMatchDto(pilot.Name, pilot.Country, pilot.LastRaceDate))
            .ToList();
    }

    [McpServerTool]
    [Description("Get a pilot's public profile: country, race days, day streak, spare freezies, patron and team, the rating and league in each cup, and the achievements earned.")]
    public async Task<PilotProfileDto> GetPilotProfile([Description(PilotNameDescription)] string pilotName)
    {
        Log.Information("Getting profile for pilot {PilotName}", pilotName);

        var profile = await _pilotProfileService.GetPilotProfileAsync(pilotName, CancellationToken.None)
                      ?? throw await PilotNotFoundAsync(pilotName);

        return new PilotProfileDto(
            profile.Name,
            profile.Country,
            profile.FirstRaceDate,
            profile.LastRaceDate,
            profile.TotalRaceDays,
            profile.CurrentDayStreak,
            profile.MaxDayStreak,
            profile.AvailableFreezes,
            profile.IsPatron,
            profile.Team?.Name,
            profile.ClassRatings
                .Select(rating => new PilotClassDto(rating.CupId, rating.ClassName, rating.GlobalRating, rating.League))
                .ToList(),
            profile.Achievements
                .Where(achievement => achievement.AchievedOn.HasValue)
                .OrderByDescending(achievement => achievement.AchievedOn)
                .Select(achievement => new PilotAchievementDto(achievement.Title, achievement.AchievedOn!.Value))
                .ToList());
    }

    [McpServerTool]
    [Description("Get a pilot's day streak: the streak, the last 7 UTC days with whether each counted (today first, still open), spare freezies, the streak that earns the next freezie, an admin freeze date if any, and recent freezies earned and spent. The streak number itself is updated nightly at 00:05 UTC for the day before.")]
    public async Task<PilotStreakDto> GetPilotStreak([Description(PilotNameDescription)] string pilotName)
    {
        Log.Information("Getting day streak for pilot {PilotName}", pilotName);

        var pilot = await FindPilotWithFreeziesAsync(pilotName);
        var today = DateTime.UtcNow.Date;
        var firstDay = today.AddDays(1 - RecentDaysShown);

        var registeredTimes = await _db.TrackTimeDeltas
            .Where(delta => delta.PilotId == pilot.Id)
            .CountingForStreakDays(firstDay, today)
            .Select(delta => delta.Date)
            .ToListAsync();

        var recentDays = Enumerable.Range(0, RecentDaysShown)
            .Select(daysAgo => today.AddDays(-daysAgo))
            .Select(day => new StreakDayDto(
                DateOnly.FromDateTime(day),
                registeredTimes.Any(time => TrackTimeDeltaQueries.CountsForStreakDay(time, day))))
            .ToList();

        return new PilotStreakDto(
            pilot.Name,
            pilot.DayStreak,
            pilot.MaxDayStreak,
            pilot.LastRaceDate,
            recentDays,
            pilot.DayStreakFreezeCount,
            (pilot.DayStreak / 30 + 1) * 30,
            pilot.DayStreakFrozenUntil,
            pilot.DayStreakFreezes
                .OrderByDescending(freezie => freezie.SpentOn ?? freezie.CreatedOn)
                .Take(RecentFreeziesShown)
                .Select(freezie => new FreezieDto(freezie.CreatedOn, freezie.SpentOn))
                .ToList());
    }

    private async Task<Pilot> FindPilotWithFreeziesAsync(string pilotName) =>
        await _db.Pilots.Include(pilot => pilot.DayStreakFreezes).FindByNameAsync(pilotName)
        ?? throw await PilotNotFoundAsync(pilotName);

    private async Task<McpException> PilotNotFoundAsync(string pilotName)
    {
        var suggestions = string.IsNullOrWhiteSpace(pilotName)
            ? []
            : await _db.Pilots
                .NameContainsIgnoringCase(pilotName.Trim())
                .OrderByDescending(pilot => pilot.LastRaceDate)
                .Select(pilot => pilot.Name)
                .Take(MaxMatches)
                .ToListAsync();

        return suggestions.Count == 0
            ? new McpException($"No pilot is named '{pilotName}'")
            : new McpException($"No pilot is named '{pilotName}'. Similar names: {string.Join(", ", suggestions)}");
    }
}

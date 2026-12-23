using FpvBattle.Application.Features.Cups;
using FpvBattle.Application.Features.Leagues;
using FpvBattle.Application.Features.Leagues.Services;
using FpvBattle.Application.Features.Teams;
using FpvBattle.Application.Services;
using FpvBattle.Application.Services.Pilots;
using FpvBattle.Domain;
using FpvBattle.Infrastructure.Persistence;
using FpvBattle.Mcp.Tools;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FpvBattle.Tests.McpTools;

public abstract class McpToolsTestBase : IDisposable
{
    protected const string OpenClass = "open-class";
    protected const string WhoopClass = "whoop-class";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private int _nextVelocidroneId = 1;
    private int _nextPilotId = 1;

    protected readonly ApplicationDbContext Db;
    protected readonly CupService Cups;
    protected readonly PilotProfileService Profiles;
    protected readonly LeaderboardCalculator Leaderboards;
    protected readonly PilotsMcpTools Pilots;
    protected readonly CompetitionsMcpTools Competitions;

    protected McpToolsTestBase()
    {
        _connection.Open();
        Db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite(_connection)
            .Options);
        Db.Database.EnsureCreated();

        Cups = new CupService(Options.Create(new CupsConfiguration
        {
            Definitions = new()
            {
                [OpenClass] = new CupOptions
                {
                    Name = "Open class",
                    IsEnabled = true,
                    Schedule = new ScheduleOptions { StartTime = "00:03" },
                    Leagues = new LeagueOptions { Enabled = true }
                },
                [WhoopClass] = new CupOptions
                {
                    Name = "Whoop class",
                    IsEnabled = true,
                    Schedule = new ScheduleOptions { StartTime = "00:03" }
                }
            }
        }));

        Profiles = new PilotProfileService(
            Db,
            Options.Create(new TeamSettings()),
            new ServiceCollection().BuildServiceProvider(),
            new RatingService(Db),
            Cups);

        Leaderboards = new LeaderboardCalculator(Db, Cups, new PointsCalculator(), Options.Create(new PaceRatingSettings()));

        Pilots = new PilotsMcpTools(Db, Profiles);
        Competitions = new CompetitionsMcpTools(Db, Cups, Leaderboards);
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }

    protected static DateTime Today => DateTime.UtcNow.Date;

    protected Pilot AddPilot(string name, DateTime? lastRaceDate = null)
    {
        var pilot = new Pilot(name) { Id = _nextPilotId++, Country = "UA", LastRaceDate = lastRaceDate, DayStreakFreezes = [] };
        Db.Set<Pilot>().Add(pilot);
        Db.SaveChanges();
        return pilot;
    }

    protected Competition AddCompetition(DateTime startedOn, CompetitionState state, params (Pilot Pilot, int TrackTime)[] times) =>
        AddCompetition(OpenClass, startedOn, state, times);

    protected Competition AddCompetition(string cupId, DateTime startedOn, CompetitionState state, params (Pilot Pilot, int TrackTime)[] times)
    {
        var velocidroneId = _nextVelocidroneId++;
        var ranked = times.OrderBy(time => time.TrackTime).ToList();

        var competition = new Competition
        {
            CupId = cupId,
            State = state,
            StartedOn = startedOn,
            Track = new Track
            {
                TrackId = velocidroneId,
                Name = $"Track {velocidroneId}",
                Scene = new Scene { SceneId = velocidroneId, Name = "Scene" }
            },
            TimeDeltas = ranked
                .Select((time, index) => new TrackTimeDelta
                {
                    PilotId = time.Pilot.Id,
                    TrackTime = time.TrackTime,
                    LocalRank = index + 1,
                    Date = startedOn.AddHours(1)
                })
                .ToList(),
            CompetitionResults = state == CompetitionState.Closed
                ? ranked
                    .Select((time, index) => new CompetitionResults
                    {
                        PilotId = time.Pilot.Id,
                        TrackTime = time.TrackTime,
                        LocalRank = index + 1,
                        Points = 10 - index
                    })
                    .ToList()
                : []
        };

        Db.Set<Competition>().Add(competition);
        Db.SaveChanges();
        return competition;
    }
}

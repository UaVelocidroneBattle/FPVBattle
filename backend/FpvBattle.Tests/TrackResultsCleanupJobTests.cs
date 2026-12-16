using FluentAssertions;
using FpvBattle.Application.Services;
using FpvBattle.Domain;
using FpvBattle.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FpvBattle.Tests;

public class TrackResultsCleanupJobTests : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _db;
    private readonly Track _track = new() { TrackId = 1, Name = "Track", Scene = new Scene { SceneId = 1, Name = "Scene" } };

    public TrackResultsCleanupJobTests()
    {
        _connection.Open();
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite(_connection)
            .Options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task ExecuteAsync_ShouldKeepTheBoardsOfARunningCompetition()
    {
        var initial = Board("initial");
        var current = Board("current");
        AddCompetition(CompetitionState.Started, initial, current);

        await RunCleanupAsync();

        RemainingBoards().Should().BeEquivalentTo([initial.Id, current.Id]);
        RemainingTimes().Should().BeEquivalentTo(["initial", "current"]);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldKeepTheFirstAndLastBoardsOfClosedAndCancelledCompetitions()
    {
        var closedInitial = Board("closed initial");
        var closedFinal = Board("closed final");
        var cancelled = Board("cancelled");
        AddCompetition(CompetitionState.Closed, closedInitial, closedFinal);
        AddCompetition(CompetitionState.Cancelled, cancelled, cancelled);

        await RunCleanupAsync();

        RemainingBoards().Should().BeEquivalentTo([closedInitial.Id, closedFinal.Id, cancelled.Id]);
        RemainingTimes().Should().BeEquivalentTo(["closed initial", "closed final", "cancelled"]);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldDeleteBoardsTheResultsUpdateReplaced()
    {
        var initial = Board("initial");
        var replaced = Board("replaced");
        var current = Board("current");
        var competition = AddCompetition(CompetitionState.Started, initial, replaced);
        competition.CurrentResults = current;
        _db.SaveChanges();

        await RunCleanupAsync();

        RemainingBoards().Should().BeEquivalentTo([initial.Id, current.Id]);
        RemainingTimes().Should().BeEquivalentTo(["initial", "current"]);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldDeleteTimesThatBelongToNoBoard()
    {
        var board = Board("kept");
        AddCompetition(CompetitionState.Closed, board, board);
        _db.Set<TrackTime>().Add(new TrackTime(globalRank: 1, name: "orphan", userId: 99, time: 1000) { ModelName = "Quad", Country = "UA" });
        _db.SaveChanges();

        await RunCleanupAsync();

        RemainingTimes().Should().BeEquivalentTo(["kept"]);
    }

    private Task RunCleanupAsync() => new TrackResultsCleanupJob(_db).ExecuteAsync(CancellationToken.None);

    private TrackResults Board(string pilotName)
    {
        var board = new TrackResults
        {
            Times = [new TrackTime(globalRank: 1, name: pilotName, userId: 1, time: 1000) { ModelName = "Quad", Country = "UA" }]
        };
        _db.Set<TrackResults>().Add(board);
        _db.SaveChanges();
        return board;
    }

    private Competition AddCompetition(CompetitionState state, TrackResults initial, TrackResults current)
    {
        var competition = new Competition { Track = _track, State = state, InitialResults = initial, CurrentResults = current };
        _db.Set<Competition>().Add(competition);
        _db.SaveChanges();
        return competition;
    }

    private List<string> RemainingBoards() => _db.Set<TrackResults>().AsNoTracking().Select(board => board.Id).ToList();

    private List<string> RemainingTimes() => _db.Set<TrackTime>().AsNoTracking().Select(time => time.PlayerName).ToList();
}

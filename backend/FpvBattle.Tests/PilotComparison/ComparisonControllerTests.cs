using FluentAssertions;
using FpvBattle.Application.Features.Cups;
using FpvBattle.Application.Features.Leagues.Services;
using FpvBattle.Application.Features.PilotComparison;
using FpvBattle.Application.Features.PilotComparison.Models;
using FpvBattle.Application.Features.PilotComparison.Services;
using FpvBattle.Domain;
using FpvBattle.Infrastructure.Persistence;
using FpvBattle.Web.Controllers.Api.Comparison;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FpvBattle.Tests.PilotComparison;

public class ComparisonControllerTests : IDisposable
{
    private const string OpenClass = "open-class";
    private const string WhoopClass = "whoop-class";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly ApplicationDbContext _db;
    private readonly ComparisonController _controller;
    private int _nextVelocidroneId = 1;
    private int _nextPilotId = 1;

    public ComparisonControllerTests()
    {
        _connection.Open();
        _db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseLazyLoadingProxies()
            .UseSqlite(_connection)
            .Options);
        _db.Database.EnsureCreated();

        var cups = new CupService(Options.Create(new CupsConfiguration
        {
            Definitions = new()
            {
                [OpenClass] = new CupOptions { Name = "Open class", IsEnabled = true },
                [WhoopClass] = new CupOptions { Name = "Whoop class", IsEnabled = true }
            }
        }));

        _controller = new ComparisonController(new PilotComparisonService(_db), new RatingService(_db), cups, _db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task HeadToHead_ShouldOnlyCompareRacesOfSelectedCup()
    {
        var (jack, mia) = (AddPilot("Jack"), AddPilot("Mia"));
        AddRace(OpenClass, DaysAgo(3), (jack, 50_000), (mia, 55_000));
        AddRace(WhoopClass, DaysAgo(3), (jack, 30_000), (mia, 20_000));

        var result = await HeadToHead("Jack", "Mia", ComparisonRange.Month);

        result.Races.Should().ContainSingle()
            .Which.GapPercent.Should().BeApproximately(10, 0.0001);
        result.ReferenceWins.Should().Be(1);
    }

    [Fact]
    public async Task HeadToHead_ShouldLeaveOutRaces_WhenTheyAreOlderThanTheRange()
    {
        var (jack, mia) = (AddPilot("Jack"), AddPilot("Mia"));
        AddRace(OpenClass, DaysAgo(10), (jack, 50_000), (mia, 55_000));
        AddRace(OpenClass, DaysAgo(60), (jack, 50_000), (mia, 45_000));

        var lastMonth = await HeadToHead("Jack", "Mia", ComparisonRange.Month);
        var allTime = await HeadToHead("Jack", "Mia", ComparisonRange.All);

        lastMonth.Races.Should().ContainSingle();
        allTime.Races.Should().HaveCount(2);
    }

    [Theory]
    [InlineData(CompetitionState.Started)]
    [InlineData(CompetitionState.Cancelled)]
    public async Task HeadToHead_ShouldLeaveOutCompetitions_WhenTheyAreNotClosed(CompetitionState state)
    {
        var (jack, mia) = (AddPilot("Jack"), AddPilot("Mia"));
        AddRace(OpenClass, DaysAgo(1), (jack, 50_000), (mia, 55_000));
        AddRace(OpenClass, DaysAgo(0), state, (jack, 50_000), (mia, 45_000));

        var result = await HeadToHead("Jack", "Mia", ComparisonRange.Month);

        result.Races.Should().ContainSingle();
        result.Reference.RacesFlown.Should().Be(1);
    }

    [Fact]
    public async Task HeadToHead_ShouldOnlyCompareRaces_WhenBothPilotsFlewThem()
    {
        var (jack, mia) = (AddPilot("Jack"), AddPilot("Mia"));
        AddRace(OpenClass, DaysAgo(3), (jack, 50_000), (mia, 55_000));
        AddRace(OpenClass, DaysAgo(2), (jack, 50_000));
        AddRace(OpenClass, DaysAgo(1), (mia, 50_000));

        var result = await HeadToHead("Jack", "Mia", ComparisonRange.Month);

        result.Races.Should().ContainSingle();
        result.Reference.RacesFlown.Should().Be(2);
        result.Rival.RacesFlown.Should().Be(2);
    }

    [Fact]
    public async Task HeadToHead_ShouldTellPilotsApart_WhenNamesDifferOnlyInCase()
    {
        var (upper, lower) = (AddPilot("Jack"), AddPilot("jack"));
        AddRace(OpenClass, DaysAgo(1), (upper, 50_000), (lower, 60_000));

        var result = await HeadToHead("jack", "Jack", ComparisonRange.Month);

        result.Reference.Name.Should().Be("jack");
        result.RivalWins.Should().Be(1);
    }

    [Fact]
    public async Task HeadToHead_ShouldReturnBadRequest_WhenSamePilotIsPickedTwice()
    {
        AddPilot("Jack");

        var response = await _controller.HeadToHead(OpenClass, "Jack", "Jack", CancellationToken.None, ComparisonRange.Month);

        response.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Theory]
    [InlineData("unknown-cup", "Jack", "Mia")]
    [InlineData(OpenClass, "Jack", "Nobody")]
    [InlineData(OpenClass, "jack", "Mia")]
    public async Task HeadToHead_ShouldReturnNotFound_WhenCupOrPilotIsUnknown(string cupId, string pilot, string rival)
    {
        AddPilot("Jack");
        AddPilot("Mia");

        var response = await _controller.HeadToHead(cupId, pilot, rival, CancellationToken.None, ComparisonRange.Month);

        response.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Pilots_ShouldListOnlyPilots_WhoFinishedARaceInTheCup()
    {
        var (jack, mia, ola) = (AddPilot("Jack"), AddPilot("mia"), AddPilot("Ola"));
        AddPilot("Idle");
        AddRace(OpenClass, DaysAgo(400), (jack, 50_000), (mia, 55_000));
        AddRace(WhoopClass, DaysAgo(1), (ola, 30_000));

        var pilots = (await _controller.Pilots(OpenClass, CancellationToken.None)).Value!;

        pilots.Select(pilot => pilot.Name).Should().Equal("Jack", "mia");
    }

    [Fact]
    public async Task Rivals_ShouldSuggestPilots_WhoRaceClosest()
    {
        var (jack, close, far) = (AddPilot("Jack"), AddPilot("Close"), AddPilot("Far"));

        for (var day = 1; day <= RivalFinder.MinSharedRaces; day++)
            AddRace(OpenClass, DaysAgo(day), (jack, 50_000), (close, 50_500), (far, 60_000));

        var rivals = (await _controller.Rivals(OpenClass, "Jack", CancellationToken.None, ComparisonRange.Month)).Value!;

        rivals.Select(rival => rival.Name).Should().Equal("Close", "Far");
        rivals[0].SharedRaces.Should().Be(RivalFinder.MinSharedRaces);
        rivals[0].MedianGapPercent.Should().BeApproximately(1, 0.0001);
    }

    private async Task<HeadToHeadModel> HeadToHead(string pilot, string rival, ComparisonRange range)
    {
        var response = await _controller.HeadToHead(OpenClass, pilot, rival, CancellationToken.None, range);

        return response.Value ?? throw new InvalidOperationException($"Expected a comparison, got {response.Result}");
    }

    private static DateTime DaysAgo(int days) => DateTime.Today.AddDays(-days).AddHours(9);

    private Pilot AddPilot(string name)
    {
        var pilot = new Pilot(name) { Id = _nextPilotId++, Country = "UA" };
        _db.Set<Pilot>().Add(pilot);
        _db.SaveChanges();
        return pilot;
    }

    private void AddRace(string cupId, DateTime startedOn, params (Pilot Pilot, int TrackTime)[] times) =>
        AddRace(cupId, startedOn, CompetitionState.Closed, times);

    private void AddRace(string cupId, DateTime startedOn, CompetitionState state, params (Pilot Pilot, int TrackTime)[] times)
    {
        var velocidroneId = _nextVelocidroneId++;

        _db.Set<Competition>().Add(new Competition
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
            CompetitionResults = times
                .OrderBy(time => time.TrackTime)
                .Select((time, index) => new CompetitionResults
                {
                    PilotId = time.Pilot.Id,
                    TrackTime = time.TrackTime,
                    LocalRank = index + 1,
                    Points = 10 - index
                })
                .ToList()
        });

        _db.SaveChanges();
    }
}

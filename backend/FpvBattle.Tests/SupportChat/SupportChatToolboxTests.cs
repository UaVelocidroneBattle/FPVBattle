using System.Text.Json;
using FluentAssertions;
using FpvBattle.Application.Features.Cups;
using FpvBattle.Application.Features.SupportChat;
using FpvBattle.Application.Features.Tracks.Queue;
using FpvBattle.Application.Features.Tracks.Scheduling;
using FpvBattle.Application.Persistence;
using FpvBattle.Application.Services;
using FpvBattle.Application.Services.Pilots;
using FpvBattle.Domain;
using FpvBattle.Mcp.SupportChat;
using FpvBattle.Tests.McpTools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FpvBattle.Tests.SupportChat;

public class SupportChatToolboxTests : McpToolsTestBase
{
    private readonly ISupportChatToolbox _toolbox;
    private readonly ApplicationUser _user;
    private readonly TrackSchedulingOptions _scheduling = new() { Enabled = true };

    public SupportChatToolboxTests()
    {
        var services = new ServiceCollection()
            .AddSingleton<IApplicationDbContext>(Db)
            .AddSingleton<ICupService>(Cups)
            .AddSingleton<IPilotProfileService>(Profiles)
            .AddSingleton<ILeaderboardCalculator>(Leaderboards)
            .AddSingleton(Options.Create(_scheduling))
            .AddSingleton<PatronQuotaPolicy>()
            .AddSingleton<TrackQueueService>()
            .AddSingleton<TrackSchedulingService>()
            .BuildServiceProvider();

        _user = new ApplicationUser { UserName = "jack@example.com", Email = "jack@example.com" };
        Db.Users.Add(_user);
        Db.SaveChanges();

        _toolbox = new SupportChatToolboxFactory(services).CreateFor(_user.Id);
    }

    [Fact]
    public void Tools_ShouldOfferThePublicMcpToolsAndTheUsersAccount()
    {
        _toolbox.Tools.Select(tool => tool.Name).Should().Contain(["find_pilot", "get_pilot_streak", "get_leaderboard_for_competition", "get_my_account"]);
        _toolbox.Tools.Single(tool => tool.Name == "get_pilot_streak").InputSchema.GetProperty("properties").TryGetProperty("pilotName", out _).Should().BeTrue();
    }

    [Fact]
    public async Task CallAsync_ShouldReturnTheSignedInUsersPilot_ForGetMyAccount()
    {
        var pilot = AddPilot("Jack");
        _user.PilotId = pilot.Id;
        Db.SaveChanges();

        (await GetMyAccountAsync()).GetProperty("pilot").GetString().Should().Be("Jack");
    }

    [Fact]
    public async Task GetMyAccount_ShouldListTheUsersWaitingTracksWithTheirPlaces()
    {
        AddQueuedTrack("Admin's track", scheduledBy: null, Today);
        AddQueuedTrack("My track", _user.Id, Today.AddHours(1));

        var waiting = (await GetMyAccountAsync()).GetProperty("trackScheduling").GetProperty("waitingTracks").EnumerateArray().Single();

        waiting.GetProperty("track").GetString().Should().Be("My track");
        waiting.GetProperty("placeInQueue").GetInt32().Should().Be(2);
    }

    [Fact]
    public async Task GetMyAccount_ShouldSayThatSchedulingIsSwitchedOff()
    {
        _scheduling.Enabled = false;

        var scheduling = (await GetMyAccountAsync()).GetProperty("trackScheduling");

        scheduling.GetProperty("cannotScheduleBecause").GetString().Should().Be(TrackSchedulingMessages.SwitchedOff);
    }

    [Fact]
    public async Task CallAsync_ShouldPassArgumentsAndReturnToolErrorsToTheModel()
    {
        AddPilot("Jackson");

        var result = await _toolbox.CallAsync("get_pilot_streak", JsonDocument.Parse("""{"pilotName":"jack"}""").RootElement, CancellationToken.None);

        result.IsError.Should().BeTrue();
        result.Content.Should().Contain("Jackson");
    }

    [Fact]
    public async Task CallAsync_ShouldKeepTheRequestedPilot_WhenTheResultIsCut()
    {
        var times = Enumerable.Range(1, 60).Select(i => (AddPilot($"Pilot with quite a long Velocidrone name {i}"), i * 1000)).ToArray();
        AddCompetition(Today.AddDays(-1).AddMinutes(3), CompetitionState.Closed, times);
        var input = JsonSerializer.SerializeToElement(new
        {
            cupId = OpenClass,
            startDate = Today.AddDays(-1),
            pilotName = "Pilot with quite a long Velocidrone name 60",
            top = 50
        });

        var result = await _toolbox.CallAsync("get_leaderboard_for_competition", input, CancellationToken.None);

        result.Content.Should().EndWith("(cut: the result was too long)");
        result.Content.Should().Contain("Pilot with quite a long Velocidrone name 60");
    }

    private async Task<JsonElement> GetMyAccountAsync()
    {
        var result = await _toolbox.CallAsync("get_my_account", JsonDocument.Parse("{}").RootElement, CancellationToken.None);

        result.IsError.Should().BeFalse();
        return JsonDocument.Parse(result.Content).RootElement;
    }

    private void AddQueuedTrack(string name, string? scheduledBy, DateTime addedOn)
    {
        var id = Db.Set<Track>().Count() + 1;
        Db.Set<QueuedTrack>().Add(new QueuedTrack
        {
            CupId = OpenClass,
            AddedOn = addedOn,
            ScheduledByUserId = scheduledBy,
            Track = new Track { TrackId = id, Name = name, Scene = new Scene { SceneId = id, Name = "Scene" } }
        });
        Db.SaveChanges();
    }
}

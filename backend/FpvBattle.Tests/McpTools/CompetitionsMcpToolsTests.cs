using FluentAssertions;
using FpvBattle.Domain;
using FpvBattle.Mcp.Dto;
using ModelContextProtocol;

namespace FpvBattle.Tests.McpTools;

public class CompetitionsMcpToolsTests : McpToolsTestBase
{
    [Fact]
    public async Task GetCurrentCompetitions_ShouldReturnOpenCompetition_WithClosingTimeAndPilotCount()
    {
        var (jack, mia) = (AddPilot("Jack"), AddPilot("Mia"));
        AddCompetition(Today.AddDays(-1).AddMinutes(3), CompetitionState.Closed, (jack, 60_000));
        var today = AddCompetition(Today.AddMinutes(3), CompetitionState.Started, (jack, 60_000), (mia, 61_000));

        var current = await Competitions.GetCurrentCompetitions();

        current.Should().ContainSingle().Which.Should().Match<CompetitionDto>(comp =>
            comp.Track == today.Track.Name &&
            comp.ClosesAt == Today.AddDays(1).AddMinutes(1) &&
            comp.PilotsFlown == 2);
    }

    [Fact]
    public async Task GetLeaderboardForCompetition_ShouldReturnTopRowsAndRequestedPilot()
    {
        var pilots = Enumerable.Range(1, 5).Select(i => AddPilot($"Pilot {i}")).ToList();
        AddCompetition(Today.AddDays(-1).AddMinutes(3), CompetitionState.Closed,
            pilots.Select((pilot, i) => (pilot, 60_000 + i * 1_000)).ToArray());

        var leaderboard = await Competitions.GetLeaderboardForCompetition(OpenClass, Today.AddDays(-1), "Pilot 5", top: 2);

        leaderboard.TotalPilots.Should().Be(5);
        leaderboard.Top.Select(row => row.Pilot).Should().Equal("Pilot 1", "Pilot 2");
        leaderboard.RequestedPilot!.Rank.Should().Be(5);
        leaderboard.RequestedPilot.Time.Should().Be("1:04.000");
    }

    [Fact]
    public async Task Leaderboards_ShouldNameNoLeague_WhenCupHasNoLeagues()
    {
        var day = Today.AddDays(-1);
        AddCompetition(WhoopClass, day.AddMinutes(3), CompetitionState.Closed, (AddPilot("Jack"), 60_000));

        var dayBoard = await Competitions.GetLeaderboardForCompetition(WhoopClass, day);
        var seasonBoard = await Competitions.GetSeasonLeaderboard(WhoopClass, day.ToString("yyyy-MM"));

        dayBoard.Top.Should().ContainSingle().Which.League.Should().BeNull();
        seasonBoard.Top.Should().ContainSingle().Which.League.Should().BeNull();
    }

    [Fact]
    public async Task GetCompetition_ShouldExplain_WhenNoCompetitionRanThatDay()
    {
        var lookup = () => Competitions.GetCompetition(OpenClass, Today.AddDays(-5));

        await lookup.Should().ThrowAsync<McpException>();
    }

    [Fact]
    public async Task GetSeasonLeaderboard_ShouldRefuseMonth_WhenNotInYearMonthFormat()
    {
        var lookup = () => Competitions.GetSeasonLeaderboard(OpenClass, "December");

        await lookup.Should().ThrowAsync<McpException>();
    }
}

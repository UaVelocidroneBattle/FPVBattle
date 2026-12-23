using FluentAssertions;
using FpvBattle.Domain;
using FpvBattle.Mcp.Dto;
using ModelContextProtocol;

namespace FpvBattle.Tests.McpTools;

public class PilotsMcpToolsTests : McpToolsTestBase
{
    [Fact]
    public async Task FindPilot_ShouldPutExactMatchFirst_WhenOtherNamesContainIt()
    {
        AddPilot("Jackson", lastRaceDate: Today);
        AddPilot("jack", lastRaceDate: Today.AddDays(-1));
        AddPilot("Jack", lastRaceDate: Today.AddDays(-30));

        var matches = await Pilots.FindPilot("Jack");

        matches.Select(match => match.Name).Should().Equal("Jack", "Jackson", "jack");
    }

    [Fact]
    public async Task FindPilot_ShouldTreatWildcardsLiterally()
    {
        AddPilot("Jack");
        AddPilot("100%_fast");

        var matches = await Pilots.FindPilot("%_");

        matches.Should().ContainSingle().Which.Name.Should().Be("100%_fast");
    }

    [Fact]
    public async Task GetPilotStreak_ShouldSuggestSimilarNames_WhenNameCaseDiffers()
    {
        AddPilot("Jack");

        var lookup = () => Pilots.GetPilotStreak("jack");

        (await lookup.Should().ThrowAsync<McpException>())
            .WithMessage("No pilot is named 'jack'. Similar names: Jack");
    }

    [Fact]
    public async Task GetPilotStreak_ShouldReportTodayAndNextFreezie_WhenPilotFlewToday()
    {
        var jack = AddPilot("Jack", lastRaceDate: Today.AddDays(-1));
        jack.DayStreak = 31;
        jack.DayStreakFreezes.Add(new DayStreakFreeze(Today.AddDays(-2)));
        Db.SaveChanges();
        AddCompetition(Today.AddMinutes(3), CompetitionState.Started, (jack, 60_000));

        var streak = await Pilots.GetPilotStreak("Jack");

        streak.RecentDays.Should().HaveCount(7);
        streak.RecentDays[0].Should().Be(new StreakDayDto(DateOnly.FromDateTime(Today), true));
        streak.SpareFreezies.Should().Be(1);
        streak.NextFreezieAtStreak.Should().Be(60);
    }

    [Fact]
    public async Task GetPilotStreak_ShouldCountTimeRegisteredJustAfterMidnight_ForThePreviousDayOnly()
    {
        var jack = AddPilot("Jack");
        var competition = AddCompetition(Today.AddDays(-3).AddMinutes(3), CompetitionState.Closed, (jack, 60_000));
        competition.TimeDeltas.Single().Date = Today.AddDays(-2).AddMinutes(1);
        Db.SaveChanges();

        var streak = await Pilots.GetPilotStreak("Jack");

        streak.RecentDays.Where(day => day.Counted).Select(day => day.Date)
            .Should().Equal(DateOnly.FromDateTime(Today.AddDays(-3)));
    }

    [Fact]
    public async Task GetPilotProfile_ShouldListOnlyEarnedAchievements()
    {
        AddPilot("Jack");

        var profile = await Pilots.GetPilotProfile("Jack");

        profile.Name.Should().Be("Jack");
        profile.Achievements.Should().BeEmpty();
        profile.Classes.Select(cup => cup.CupId).Should().BeEquivalentTo(OpenClass, WhoopClass);
    }
}

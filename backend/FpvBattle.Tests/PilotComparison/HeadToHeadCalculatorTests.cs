using FluentAssertions;
using FpvBattle.Application.Features.PilotComparison.Models;
using FpvBattle.Application.Features.PilotComparison.Services;

namespace FpvBattle.Tests.PilotComparison;

public class HeadToHeadCalculatorTests
{
    private static readonly DateTime FirstDay = new(2026, 10, 1);

    /// <summary>One race a day, with the reference always on 100 s and the rival off by the given percent.</summary>
    private static List<SharedRace> RacesWithGaps(params double[] gapPercents) =>
        gapPercents.Select((gap, day) => Race(day, 100_000, (int)Math.Round(100_000 * (1 + gap / 100)))).ToList();

    private static SharedRace Race(int day, int referenceTime, int rivalTime) =>
        new(FirstDay.AddDays(day), "Track", "Scene", referenceTime, rivalTime);

    [Fact]
    public void Calculate_ShouldCountWinsLossesAndTies()
    {
        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(5, 3, -2, 0, 1));

        result.ReferenceWins.Should().Be(3);
        result.RivalWins.Should().Be(1);
        result.Ties.Should().Be(1);
    }

    [Fact]
    public void Calculate_ShouldShowPositiveGap_WhenReferenceWasAhead()
    {
        var race = Race(0, referenceTime: 50_000, rivalTime: 55_000);

        var result = HeadToHeadCalculator.Calculate([race]);

        result.Races.Single().Race.GapPercent.Should().BeApproximately(10, 0.0001);
        result.Races.Single().Race.Outcome.Should().Be(RaceOutcome.ReferenceAhead);
    }

    [Theory]
    [InlineData(new double[] { 4, -1, 2 }, 2)]
    [InlineData(new double[] { 4, -1, 2, 6 }, 3)]
    public void Calculate_ShouldTakeMedianGap(double[] gaps, double expectedMedian)
    {
        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(gaps));

        result.MedianGapPercent.Should().BeApproximately(expectedMedian, 0.0001);
    }

    [Fact]
    public void Calculate_ShouldShortenTrendWindow_AtStartOfSeries()
    {
        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(2, 4, 9));

        result.Races.Select(race => race.TrendGapPercent)
            .Should().Equal([2, 3, 4], (actual, expected) => Math.Abs(actual - expected) < 0.0001);
    }

    [Fact]
    public void Calculate_ShouldKeepTrendSteady_WhenOneRaceIsACrash()
    {
        var gaps = Enumerable.Repeat(2.0, HeadToHeadCalculator.TrendWindow - 1).Append(-55).ToArray();

        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(gaps));

        result.Races[^1].TrendGapPercent.Should().BeApproximately(2, 0.0001);
    }

    [Fact]
    public void Calculate_ShouldOnlyLookBackOverTrendWindow()
    {
        var gaps = Enumerable.Repeat(-5.0, 5).Concat(Enumerable.Repeat(5.0, HeadToHeadCalculator.TrendWindow)).ToArray();

        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(gaps));

        result.Races[^1].TrendGapPercent.Should().BeApproximately(5, 0.0001);
    }

    [Fact]
    public void Calculate_ShouldOrderRacesOldestFirst()
    {
        var result = HeadToHeadCalculator.Calculate([Race(2, 100, 110), Race(0, 100, 120), Race(1, 100, 130)]);

        result.Races.Select(race => race.Race.Date).Should().BeInAscendingOrder();
    }

    [Fact]
    public void Calculate_ShouldReportCurrentStreak()
    {
        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(3, -1, -2, -4));

        result.Streak.Should().Be(new WinStreak(RaceOutcome.RivalAhead, 3));
    }

    [Fact]
    public void Calculate_ShouldReportNoStreak_WhenLatestRaceWasATie()
    {
        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(3, 4, 0));

        result.Streak.Should().BeNull();
    }

    [Fact]
    public void Calculate_ShouldKeepLatestOutcomesInForm()
    {
        var gaps = Enumerable.Repeat(-1.0, 5).Concat(Enumerable.Repeat(1.0, HeadToHeadCalculator.FormLength)).ToArray();

        var result = HeadToHeadCalculator.Calculate(RacesWithGaps(gaps));

        result.Form.Should().HaveCount(HeadToHeadCalculator.FormLength)
            .And.AllBeEquivalentTo(RaceOutcome.ReferenceAhead);
    }

    [Fact]
    public void Calculate_ShouldReturnEmptyComparison_WhenNoRacesWereShared()
    {
        var result = HeadToHeadCalculator.Calculate([]);

        result.MedianGapPercent.Should().BeNull();
        result.Streak.Should().BeNull();
        result.Races.Should().BeEmpty();
        result.Form.Should().BeEmpty();
    }
}

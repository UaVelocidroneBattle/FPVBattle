using System.Globalization;
using FluentAssertions;
using FpvBattle.Application.Persistence.Queries;

namespace FpvBattle.Tests;

public class StreakDayWindowTests
{
    private static readonly DateTime Monday = new(2026, 12, 14);
    private static readonly DateTime Tuesday = Monday.AddDays(1);

    [Theory]
    [InlineData("2026-12-14 00:02:00", true)]
    [InlineData("2026-12-14 23:59:59", true)]
    [InlineData("2026-12-15 00:00:05", true)]
    [InlineData("2026-12-14 00:00:05", false)]
    [InlineData("2026-12-15 00:02:00", false)]
    public void CountsForStreakDay_ShouldUseTheDayFromTwoMinutesPastMidnight(string registeredOn, bool countsForMonday)
    {
        TrackTimeDeltaQueries.CountsForStreakDay(DateTime.Parse(registeredOn, CultureInfo.InvariantCulture), Monday).Should().Be(countsForMonday);
    }

    [Fact]
    public void CountsForStreakDay_ShouldNotCountMidnightPoll_ForTheNewDay()
    {
        var lastPollOfMonday = Tuesday.AddSeconds(5);

        TrackTimeDeltaQueries.CountsForStreakDay(lastPollOfMonday, Tuesday).Should().BeFalse();
    }
}

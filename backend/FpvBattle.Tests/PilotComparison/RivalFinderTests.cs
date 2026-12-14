using FluentAssertions;
using FpvBattle.Application.Features.PilotComparison.Models;
using FpvBattle.Application.Features.PilotComparison.Services;

namespace FpvBattle.Tests.PilotComparison;

public class RivalFinderTests
{
    private static RivalCandidate Candidate(string name, double gap, int races = RivalFinder.MinSharedRaces) =>
        new(name, "UA", Enumerable.Repeat(gap, races).ToList());

    [Fact]
    public void Find_ShouldSkipCandidates_WhenTooFewRacesWereShared()
    {
        var rivals = RivalFinder.Find([Candidate("Close", 0.1, RivalFinder.MinSharedRaces - 1), Candidate("Regular", 3)]);

        rivals.Select(rival => rival.Name).Should().Equal("Regular");
    }

    [Fact]
    public void Find_ShouldRankByClosestGap_OnEitherSide()
    {
        var rivals = RivalFinder.Find([Candidate("Far", 8), Candidate("Faster", -0.5), Candidate("Slower", 1)]);

        rivals.Select(rival => rival.Name).Should().Equal("Faster", "Slower", "Far");
    }

    [Fact]
    public void Find_ShouldReturnAtMostFiveRivals()
    {
        var candidates = Enumerable.Range(1, 8).Select(i => Candidate($"Pilot{i}", i));

        RivalFinder.Find(candidates).Should().HaveCount(RivalFinder.MaxSuggestions);
    }
}

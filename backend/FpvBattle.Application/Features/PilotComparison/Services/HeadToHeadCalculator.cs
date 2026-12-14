using FpvBattle.Application.Features.PilotComparison.Models;

namespace FpvBattle.Application.Features.PilotComparison.Services;

public static class HeadToHeadCalculator
{
    public const int TrendWindow = 10;
    public const int FormLength = 10;

    public static HeadToHead Calculate(IEnumerable<SharedRace> races)
    {
        var ordered = races.OrderBy(race => race.Date).ToList();
        var gaps = ordered.Select(race => race.GapPercent).ToList();

        return new HeadToHead(
            ReferenceWins: ordered.Count(race => race.Outcome == RaceOutcome.ReferenceAhead),
            RivalWins: ordered.Count(race => race.Outcome == RaceOutcome.RivalAhead),
            Ties: ordered.Count(race => race.Outcome == RaceOutcome.Tie),
            MedianGapPercent: gaps.Count == 0 ? null : gaps.Median(),
            Form: ordered.TakeLast(FormLength).Select(race => race.Outcome).ToList(),
            Streak: CurrentStreak(ordered),
            Races: ordered
                .Select((race, index) => new ComparedRace(race, TrendAt(gaps, index)))
                .ToList());
    }

    // Shorter at the start of the range, until enough races have been flown.
    private static double TrendAt(IReadOnlyList<double> gaps, int index)
    {
        var start = Math.Max(0, index - TrendWindow + 1);

        return gaps.Skip(start).Take(index - start + 1).Median();
    }

    private static WinStreak? CurrentStreak(IReadOnlyList<SharedRace> ordered)
    {
        if (ordered.Count == 0)
            return null;

        var holder = ordered[^1].Outcome;

        if (holder == RaceOutcome.Tie)
            return null;

        var length = ordered.Reverse().TakeWhile(race => race.Outcome == holder).Count();

        return new WinStreak(holder, length);
    }
}

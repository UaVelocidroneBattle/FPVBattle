using FpvBattle.Application.Features.PilotComparison.Models;

namespace FpvBattle.Application.Features.PilotComparison.Services;

/// <summary>
/// Picks the pilots who race closest to a given pilot: the smallest typical gap, among those
/// who flew enough races with them for that gap to mean something.
/// </summary>
public static class RivalFinder
{
    public const int MinSharedRaces = 10;
    public const int MaxSuggestions = 5;

    public static IReadOnlyList<SuggestedRival> Find(IEnumerable<RivalCandidate> candidates)
    {
        return candidates
            .Where(candidate => candidate.GapPercents.Count >= MinSharedRaces)
            .Select(candidate => new SuggestedRival(
                candidate.Name,
                candidate.Country,
                candidate.GapPercents.Count,
                candidate.GapPercents.Median()))
            .OrderBy(rival => Math.Abs(rival.MedianGapPercent))
            .ThenByDescending(rival => rival.SharedRaces)
            .Take(MaxSuggestions)
            .ToList();
    }
}

namespace FpvBattle.Application.Features.PilotComparison.Models;

/// <param name="GapPercents">One per race flown together, measured as <see cref="SharedRace.GapPercent"/> from the reference.</param>
public sealed record RivalCandidate(string Name, string? Country, IReadOnlyList<double> GapPercents);

public sealed record SuggestedRival(string Name, string? Country, int SharedRaces, double MedianGapPercent);

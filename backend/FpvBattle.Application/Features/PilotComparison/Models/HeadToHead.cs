namespace FpvBattle.Application.Features.PilotComparison.Models;

/// <param name="Form">Outcomes of the latest races, oldest first.</param>
/// <param name="Streak">The run of wins one pilot is on, or <c>null</c> when the latest race was a tie or there are none.</param>
/// <param name="Races">Every shared race, oldest first.</param>
public sealed record HeadToHead(
    int ReferenceWins,
    int RivalWins,
    int Ties,
    double? MedianGapPercent,
    IReadOnlyList<RaceOutcome> Form,
    WinStreak? Streak,
    IReadOnlyList<ComparedRace> Races);

public sealed record WinStreak(RaceOutcome Holder, int Length);

/// <param name="TrendGapPercent">Median gap of this race and the ones just before it, which a single crash can't swing.</param>
public sealed record ComparedRace(SharedRace Race, double TrendGapPercent);

using FpvBattle.Application.Services;

namespace FpvBattle.Application.Features.PilotComparison.Models;

/// <summary>A closed competition that both the reference and the rival flew.</summary>
/// <param name="ReferenceTime">Milliseconds.</param>
/// <param name="RivalTime">Milliseconds.</param>
public sealed record SharedRace(DateTime Date, string TrackName, string SceneName, int ReferenceTime, int RivalTime)
{
    /// <summary>
    /// How much slower the rival was than the reference, as a share of the reference time.
    /// Positive means the reference was ahead.
    /// </summary>
    public double GapPercent => ReferenceTimeCalculator.GapPercent(RivalTime, ReferenceTime);

    public RaceOutcome Outcome => ReferenceTime.CompareTo(RivalTime) switch
    {
        < 0 => RaceOutcome.ReferenceAhead,
        > 0 => RaceOutcome.RivalAhead,
        _ => RaceOutcome.Tie
    };
}

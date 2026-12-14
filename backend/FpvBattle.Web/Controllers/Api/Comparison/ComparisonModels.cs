using FpvBattle.Application.Features.PilotComparison.Models;

namespace FpvBattle.Web.Controllers.Api.Comparison;

public record ComparablePilotModel(string Name, string? Country);

/// <param name="PaceRank">Place in the cup's latest pace rating, if the pilot is in it.</param>
/// <param name="RacesFlown">Finished races in the cup within the selected range.</param>
public record ComparedPilotModel(string Name, string? Country, string? League, int? PaceRank, int RacesFlown);

/// <param name="MedianGapPercent">Typical gap from the reference to the rival; positive means the reference was ahead.</param>
/// <param name="Form">Outcomes of the latest races, oldest first.</param>
/// <param name="Races">Every race both flew in the range, oldest first.</param>
public record HeadToHeadModel(
    ComparedPilotModel Reference,
    ComparedPilotModel Rival,
    int ReferenceWins,
    int RivalWins,
    int Ties,
    double? MedianGapPercent,
    IReadOnlyList<RaceOutcome> Form,
    WinStreakModel? Streak,
    IReadOnlyList<SharedRaceModel> Races);

public record WinStreakModel(RaceOutcome Holder, int Length);

/// <param name="ReferenceTime">Milliseconds.</param>
/// <param name="RivalTime">Milliseconds.</param>
/// <param name="GapPercent">How much slower the rival was than the reference; positive means the reference was ahead.</param>
/// <param name="TrendGapPercent">Median gap over this race and the ones just before it.</param>
public record SharedRaceModel(
    DateTime Date,
    string TrackName,
    string SceneName,
    int ReferenceTime,
    int RivalTime,
    RaceOutcome Outcome,
    double GapPercent,
    double TrendGapPercent);

/// <param name="MedianGapPercent">Typical gap from the selected pilot to this one; positive means the selected pilot was ahead.</param>
public record SuggestedRivalModel(string Name, string? Country, int SharedRaces, double MedianGapPercent);

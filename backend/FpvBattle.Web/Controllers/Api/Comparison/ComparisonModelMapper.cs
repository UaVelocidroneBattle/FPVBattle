using FpvBattle.Application.Features.PilotComparison.Models;

namespace FpvBattle.Web.Controllers.Api.Comparison;

public static class ComparisonModelMapper
{
    public static ComparablePilotModel ToModel(this ComparablePilot pilot) => new(pilot.Name, pilot.Country);

    public static SuggestedRivalModel ToModel(this SuggestedRival rival) =>
        new(rival.Name, rival.Country, rival.SharedRaces, rival.MedianGapPercent);

    public static HeadToHeadModel ToModel(this HeadToHead headToHead, ComparedPilotModel reference, ComparedPilotModel rival) => new(
        reference,
        rival,
        headToHead.ReferenceWins,
        headToHead.RivalWins,
        headToHead.Ties,
        headToHead.MedianGapPercent,
        headToHead.Form,
        headToHead.Streak is { } streak ? new WinStreakModel(streak.Holder, streak.Length) : null,
        headToHead.Races.Select(ToModel).ToList());

    private static SharedRaceModel ToModel(ComparedRace compared) => new(
        compared.Race.Date,
        compared.Race.TrackName,
        compared.Race.SceneName,
        compared.Race.ReferenceTime,
        compared.Race.RivalTime,
        compared.Race.Outcome,
        compared.Race.GapPercent,
        compared.TrendGapPercent);
}

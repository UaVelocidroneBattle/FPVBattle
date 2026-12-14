using System.Text.Json.Serialization;

namespace FpvBattle.Application.Features.PilotComparison.Models;

[JsonConverter(typeof(JsonStringEnumConverter<RaceOutcome>))]
public enum RaceOutcome
{
    ReferenceAhead,
    RivalAhead,
    Tie
}

namespace FpvBattle.Mcp.Dto;

public record CompetitionDto(
    string CupId,
    string State,
    DateTime StartedOn,
    DateTime ClosesAt,
    string Track,
    string Scene,
    string? QuadOfTheDay,
    int PilotsFlown,
    DateTime? LastTimeRegisteredAt);

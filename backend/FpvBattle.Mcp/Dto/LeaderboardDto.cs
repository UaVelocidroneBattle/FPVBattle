namespace FpvBattle.Mcp.Dto;

public record LeaderboardDto<TRow>(int TotalPilots, IReadOnlyList<TRow> Top, TRow? RequestedPilot) where TRow : class;

public record DayLeaderboardRowDto(
    int Rank,
    string Pilot,
    string? League,
    string Time,
    int Points,
    string? Quad,
    double? GapToLeaderPercent,
    int VelocidroneRank);

public record SeasonLeaderboardRowDto(int Rank, string Pilot, string? League, int Points, string Country);

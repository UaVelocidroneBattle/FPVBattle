namespace FpvBattle.Mcp.Dto;

public record LeaderboardDto<TRow>(int TotalPilots, TRow? RequestedPilot, IReadOnlyList<TRow> Top) where TRow : class;

public record DayLeaderboardRowDto(
    int Rank,
    string Pilot,
    string? League,
    string Time,
    int Points,
    string? Quad,
    double? GapToDaysTop3Percent,
    int VelocidroneRank);

public record SeasonLeaderboardRowDto(int Rank, string Pilot, string? League, int Points, string Country);

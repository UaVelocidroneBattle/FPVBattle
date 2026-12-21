namespace FpvBattle.Mcp.Dto;

public record PilotMatchDto(string Name, string Country, DateTime? LastRaceDate);

public record PilotProfileDto(
    string Name,
    string Country,
    DateTime? FirstRaceDate,
    DateTime? LastRaceDate,
    int TotalRaceDays,
    int DayStreak,
    int MaxDayStreak,
    int SpareFreezies,
    bool IsPatron,
    string? Team,
    IReadOnlyList<PilotClassDto> Classes,
    IReadOnlyList<PilotAchievementDto> Achievements);

public record PilotClassDto(string CupId, string ClassName, int? GlobalRating, string? League);

public record PilotAchievementDto(string Title, DateTime AchievedOn);

public record PilotStreakDto(
    string Pilot,
    int DayStreak,
    int MaxDayStreak,
    DateTime? LastCountedDay,
    IReadOnlyList<StreakDayDto> RecentDays,
    int SpareFreezies,
    int NextFreezieAtStreak,
    DateTime? StreakFrozenUntil,
    IReadOnlyList<FreezieDto> RecentFreezies);

public record StreakDayDto(DateOnly Date, bool Counted);

public record FreezieDto(DateTime EarnedOn, DateTime? SpentOn);

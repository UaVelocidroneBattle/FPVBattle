namespace FpvBattle.Application.Features.Cups;

/// <summary>
/// Root configuration for all cups in appsettings.json
/// </summary>
public class CupsConfiguration
{
    public const string SectionName = "Cups";

    public Dictionary<string, CupOptions> Definitions { get; set; } = new();
}

/// <summary>
/// Configuration options for a single cup (competition type)
/// </summary>
public class CupOptions
{
    public string Name { get; set; } = string.Empty;

    public bool IsEnabled { get; set; }

    public ScheduleOptions Schedule { get; set; } = new();

    public TrackFilterOptions TrackFilter { get; set; } = new();

    public ChannelOptions Channels { get; set; } = new();

    public int[] QuadClasses { get; set; } = [];

    public QuadOfTheDayOptions QuadOfTheDay { get; set; } = new();

    public LeagueOptions Leagues { get; set; } = new();
}

/// <summary>
/// Scheduling configuration for competition start/stop times
/// </summary>
public class ScheduleOptions
{
    /// <summary>
    /// Start time in HH:mm format (e.g., "15:03")
    /// </summary>
    public string StartTime { get; set; } = "15:03";

    /// <summary>
    /// Time zone for the schedule (e.g., "UTC")
    /// </summary>
    public string TimeZone { get; set; } = "UTC";

    public static readonly TimeSpan StopBeforeStart = TimeSpan.FromMinutes(2);

    public DateTime GetClosingTime(DateTime startedOn)
    {
        var closingTime = startedOn.Date + TimeSpan.Parse(StartTime) - StopBeforeStart;

        while (closingTime <= startedOn)
            closingTime = closingTime.AddDays(1);

        return closingTime;
    }
}

/// <summary>
/// Track filtering configuration for cup-specific track selection
/// </summary>
public class TrackFilterOptions
{
    /// <summary>
    /// Patterns to exclude tracks by their names or parts of the names
    /// </summary>
    public List<string> BlacklistPatterns { get; set; } = new();

    /// <summary>
    /// Allowed scenes by Velocidrone scene id. The value is a readable label only
    /// </summary>
    public Dictionary<int, string> WhitelistScenes { get; set; } = new();

    /// <summary>
    /// To include only tracks by these types
    /// </summary>
    public List<int> WhitelistTrackTypes { get; set; } = new();

    /// <summary>
    /// To exclude tracks by these types
    /// </summary>
    public List<int> BlacklistTrackTypes { get; set; } = new();
}

/// <summary>
/// Channel configuration for Discord and Telegram
/// </summary>
public class ChannelOptions
{
    public TelegramChannelOptions? Telegram { get; set; }

    public DiscordChannelOptions? Discord { get; set; }
}

/// <summary>
/// Telegram-specific channel configuration
/// </summary>
public class TelegramChannelOptions
{
    /// <summary>
    /// Telegram channel ID (e.g., "-1001234567890")
    /// </summary>
    public string ChannelId { get; set; } = string.Empty;
}

/// <summary>
/// Discord-specific channel configuration
/// </summary>
public class DiscordChannelOptions
{
    /// <summary>
    /// Discord channel name (e.g., "open-class-daily")
    /// </summary>
    public string Channel { get; set; } = string.Empty;
}

/// <summary>
/// Configuration for the quad-of-the-day feature
/// </summary>
public class QuadOfTheDayOptions
{
    /// <summary>
    /// Enables the feature in the cup
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Probability of quad-of-the-day being triggered, in percent (0–100)
    /// </summary>
    public int Probability { get; set; }

    /// <summary>
    /// Pool of quad names to randomly select from
    /// </summary>
    public string[] Quads { get; set; } = [];
}

/// <summary>
/// Configuration for the leagues
/// </summary>
public class LeagueOptions
{
    public bool Enabled { get; set; }
    public string OthersName { get; set; } = "Others";
    public List<LeagueDescriptor> Definitions { get; set; } = new();

    public IReadOnlyList<string> GetAllLeagueNames() =>
        Definitions.OrderBy(d => d.Order).Select(d => d.Name).Append(OthersName).ToList();

    /// <summary>
    /// Returns null if the league is not among the currently configured definitions
    /// (e.g. it was renamed or removed since a pilot was assigned to it).
    /// </summary>
    public int? GetLeagueOrder(string leagueName)
    {
        return Definitions.FirstOrDefault(d => d.Name == leagueName)?.Order;
    }
}

public class LeagueDescriptor
{
    public string Name { get; set; } = string.Empty;
    public int Size { get; set; }
    public int Order { get; set; }
    public string? Color { get; set; }
}

using System.Text.Json.Serialization;

namespace FpvBattle.Application.Features.PilotComparison;

[JsonConverter(typeof(JsonStringEnumConverter<ComparisonRange>))]
public enum ComparisonRange
{
    Month,
    HalfYear,
    Year,
    All
}

public static class ComparisonRangeExtensions
{
    /// <returns>The first day the range covers, or <c>null</c> for the whole history.</returns>
    public static DateTime? StartsOn(this ComparisonRange range, DateTime today) => range switch
    {
        ComparisonRange.Month => today.Date.AddMonths(-1),
        ComparisonRange.HalfYear => today.Date.AddMonths(-6),
        ComparisonRange.Year => today.Date.AddYears(-1),
        ComparisonRange.All => null,
        _ => throw new ArgumentOutOfRangeException(nameof(range), range, null)
    };
}

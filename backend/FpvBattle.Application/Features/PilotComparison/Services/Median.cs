namespace FpvBattle.Application.Features.PilotComparison.Services;

internal static class MedianExtensions
{
    public static double Median(this IEnumerable<double> values)
    {
        var sorted = values.Order().ToList();

        if (sorted.Count == 0)
            throw new InvalidOperationException("The median of no values is undefined.");

        var middle = sorted.Count / 2;

        return sorted.Count % 2 == 1
            ? sorted[middle]
            : (sorted[middle - 1] + sorted[middle]) / 2;
    }
}

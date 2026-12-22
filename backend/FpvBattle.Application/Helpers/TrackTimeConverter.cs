using System.Globalization;

namespace FpvBattle.Application.Helpers;

public static class TrackTimeConverter
{
    public static string MsToSec(int ms) => (ms / 1000.0).ToString(CultureInfo.InvariantCulture);

    public static string ToLapTime(int ms)
    {
        var time = TimeSpan.FromMilliseconds(ms);

        return time.TotalMinutes >= 1
            ? $"{(int)time.TotalMinutes}:{time.Seconds:00}.{time.Milliseconds:000}"
            : $"{time.Seconds}.{time.Milliseconds:000}";
    }
}

using FpvBattle.Domain;

namespace FpvBattle.Application.Persistence.Queries;

public static class TrackTimeDeltaQueries
{
    // The last poll of a day runs at midnight, so its times are stamped a few seconds into the next day.
    private static readonly TimeSpan LateTimeGrace = TimeSpan.FromMinutes(2);

    public static bool CountsForStreakDay(DateTime registeredOn, DateTime day)
    {
        var (from, to) = StreakWindow(day, day);
        return registeredOn >= from && registeredOn < to;
    }

    private static (DateTime From, DateTime To) StreakWindow(DateTime firstDay, DateTime lastDay) =>
        (firstDay.Date + LateTimeGrace, lastDay.Date.AddDays(1) + LateTimeGrace);

    extension(IQueryable<TrackTimeDelta> deltas)
    {
        public IQueryable<TrackTimeDelta> CountingForStreakDays(DateTime firstDay, DateTime lastDay)
        {
            var (from, to) = StreakWindow(firstDay, lastDay);
            return deltas.Where(delta => delta.Date >= from && delta.Date < to);
        }
    }
}

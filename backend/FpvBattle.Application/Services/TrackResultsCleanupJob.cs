using FpvBattle.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FpvBattle.Application.Services;

public class TrackResultsCleanupJob
{
    private const int BatchSize = 10_000;

    private static readonly ILogger Log = Serilog.Log.ForContext<TrackResultsCleanupJob>();

    private readonly IApplicationDbContext _db;

    public TrackResultsCleanupJob(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task ExecuteAsync(CancellationToken ct)
    {
        var deletedTimes = await DeleteUnusedTimesAsync(ct);

        var deletedBoards = await _db.TrackResults
            .Where(board => !BoardsInUse().Contains(board.Id) && !board.Times.Any())
            .ExecuteDeleteAsync(ct);

        if (deletedBoards > 0 || deletedTimes > 0)
            Log.Information("Deleted {BoardCount} unused leaderboard snapshots with {TimeCount} times", deletedBoards, deletedTimes);
    }

    private async Task<int> DeleteUnusedTimesAsync(CancellationToken ct)
    {
        var unusedTimes = _db.TrackTimes
            .Where(time => time.TrackResultsId == null || !BoardsInUse().Contains(time.TrackResultsId))
            .OrderBy(time => time.Id);

        var total = 0;
        int deleted;

        do
        {
            deleted = await unusedTimes.Take(BatchSize).ExecuteDeleteAsync(ct);
            total += deleted;
        } while (deleted == BatchSize);

        return total;
    }

    private IQueryable<string> BoardsInUse()
    {
        var initialBoards = _db.Competitions
            .Where(competition => competition.InitialResultsId != null)
            .Select(competition => competition.InitialResultsId!);

        var currentBoards = _db.Competitions
            .Where(competition => competition.CurrentResultsId != null)
            .Select(competition => competition.CurrentResultsId!);

        return initialBoards.Union(currentBoards);
    }
}

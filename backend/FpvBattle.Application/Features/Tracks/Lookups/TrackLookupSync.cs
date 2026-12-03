using FpvBattle.Application.API.Velocidrone;
using FpvBattle.Application.API.Velocidrone.Dto;
using FpvBattle.Application.Features.Tracks.Queue;
using FpvBattle.Application.Persistence;
using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FpvBattle.Application.Features.Tracks.Lookups;

/// <summary>
/// Mirrors Velocidrone's scenes and official tracks into the database, the only place track picks read from.
/// Rows that disappear from Velocidrone are soft deleted, because competitions and raced queue entries keep pointing at them.
/// A deleted track can never be raced, so it leaves the queue: a patron who scheduled it gets the slot back.
/// </summary>
public class TrackLookupSync
{
    private const double MinimumReturnedShare = 0.5;

    private static readonly ILogger Log = Serilog.Log.ForContext<TrackLookupSync>();

    private readonly IApplicationDbContext _db;
    private readonly IVelocidroneClient _velocidrone;

    public TrackLookupSync(IApplicationDbContext db, IVelocidroneClient velocidrone)
    {
        _db = db;
        _velocidrone = velocidrone;
    }

    public async Task<TrackLookupSyncResult> SyncAsync(CancellationToken ct)
    {
        var sceneries = (await _velocidrone.ScenesAsync(ct)).DistinctBy(s => s.scenery_id).ToList();
        var officialTracks = (await _velocidrone.TracksAsync(ct)).DistinctBy(t => t.track_id).ToList();
        var listedTracks = OnListedScenes(officialTracks, sceneries);

        var scenes = new LookupIndex<Scene>(await _db.Scenes.ToListAsync(ct), s => s.SceneId);
        var storedTracks = await _db.Tracks.ToListAsync(ct);
        var tracks = new LookupIndex<Track>(storedTracks, t => t.TrackId);

        foreach (var scenery in sceneries)
            UpsertScene(scenes, scenery.scenery_id, scenery.scenery_name);

        foreach (var officialTrack in listedTracks)
            UpsertTrack(tracks, officialTrack, scenes.Find(officialTrack.scenery_id)!);

        DeleteNotReturned(scenes, sceneries.Count, "scenes");
        DeleteNotReturned(tracks, listedTracks.Count, "tracks");
        await DequeueDeletedTracksAsync(storedTracks, ct);

        await _db.SaveChangesAsync(ct);

        LogCounts("Scenes", scenes.Counts);
        LogCounts("Tracks", tracks.Counts);

        return new TrackLookupSyncResult(scenes.Counts, tracks.Counts);
    }

    private static List<TrackDto> OnListedScenes(List<TrackDto> officialTracks, List<SceneryDto> sceneries)
    {
        var listedSceneIds = sceneries.Select(s => s.scenery_id).ToHashSet();
        var onUnlistedScenes = officialTracks.Where(t => !listedSceneIds.Contains(t.scenery_id)).ToList();

        if (onUnlistedScenes.Count > 0)
        {
            Log.Information("Skipping {TrackCount} official tracks on scenes {SceneIds}, which Velocidrone's scene list does not return",
                onUnlistedScenes.Count, onUnlistedScenes.Select(t => t.scenery_id).Distinct().Order());
        }

        return officialTracks.Except(onUnlistedScenes).ToList();
    }

    private void UpsertScene(LookupIndex<Scene> scenes, int velocidroneId, string name)
    {
        if (scenes.Find(velocidroneId) is not { } scene)
        {
            scene = new Scene { SceneId = velocidroneId, Name = name };
            _db.Scenes.Add(scene);
            scenes.Added(velocidroneId, scene);
            return;
        }

        var changed = scene.Name != name;
        scene.Name = name;
        scenes.Returned(velocidroneId, scene, changed);
    }

    private void UpsertTrack(LookupIndex<Track> tracks, TrackDto officialTrack, Scene scene)
    {
        if (tracks.Find(officialTrack.track_id) is not { } track)
        {
            track = new Track
            {
                TrackId = officialTrack.track_id,
                Name = officialTrack.track_name,
                Type = officialTrack.type,
                Scene = scene
            };
            _db.Tracks.Add(track);
            tracks.Added(track.TrackId, track);
            return;
        }

        var changed = track.Name != officialTrack.track_name
                      || track.Type != officialTrack.type
                      || track.SceneId != scene.Id;

        track.Name = officialTrack.track_name;
        track.Type = officialTrack.type;
        track.Scene = scene;
        tracks.Returned(track.TrackId, track, changed);
    }

    private async Task DequeueDeletedTracksAsync(IEnumerable<Track> storedTracks, CancellationToken ct)
    {
        var deletedTrackIds = storedTracks.Where(track => track.IsDeleted).Select(track => track.Id).ToList();

        var waiting = await _db.QueuedTracks
            .NotUsed()
            .Where(queued => deletedTrackIds.Contains(queued.TrackId))
            .ToListAsync(ct);

        foreach (var queued in waiting)
        {
            Log.Information("Removing track {TrackId} from the {CupId} queue: Velocidrone no longer returns it", queued.TrackId, queued.CupId);
            _db.QueuedTracks.Remove(queued);
        }
    }

    private static void DeleteNotReturned<T>(LookupIndex<T> lookup, int returnedCount, string kind)
        where T : class, ISoftDeletable
    {
        if (returnedCount < lookup.AvailableBefore * MinimumReturnedShare)
        {
            Log.Warning("Velocidrone returned only {ReturnedCount} {Kind} while {AvailableCount} are available, skipping deletions",
                returnedCount, kind, lookup.AvailableBefore);
            return;
        }

        foreach (var row in lookup.AvailableButNotReturned())
            lookup.Deleted(row);
    }

    private static void LogCounts(string kind, LookupSyncCounts counts) =>
        Log.Information("{Kind} synced from Velocidrone: {Added} added, {Updated} updated, {Restored} restored, {Deleted} deleted",
            kind, counts.Added, counts.Updated, counts.Restored, counts.Deleted);
}

using FpvBattle.Application.Features.PilotComparison.Models;
using FpvBattle.Application.Persistence;
using FpvBattle.Application.Persistence.Queries;
using FpvBattle.Application.Services;
using FpvBattle.Domain;
using Microsoft.EntityFrameworkCore;

namespace FpvBattle.Application.Features.PilotComparison.Services;

/// <summary>
/// Reads what the compare pilots page needs from finished competitions of one cup.
/// The running competition is left out: its times still change.
/// </summary>
public class PilotComparisonService
{
    private readonly IApplicationDbContext _db;

    public PilotComparisonService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ComparablePilot>> GetPilotsAsync(string cupId, CancellationToken ct)
    {
        var results = _db.CompetitionResults.ForCup(cupId).OnClosedCompetitions();

        var pilots = await _db.Pilots
            .Where(pilot => results.Any(result => result.PilotId == pilot.Id))
            .Select(pilot => new ComparablePilot(pilot.Name, pilot.Country))
            .ToListAsync(ct);

        return pilots.OrderBy(pilot => pilot.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public async Task<HeadToHead> CompareAsync(string cupId, Pilot reference, Pilot rival, DateTime? since, CancellationToken ct)
    {
        var races = await (
                from mine in ResultsOf(reference, cupId, since)
                join theirs in _db.CompetitionResults.ForPilot(rival.Id) on mine.CompetitionId equals theirs.CompetitionId
                select new SharedRace(
                    mine.Competition.StartedOn,
                    mine.Competition.Track.Name,
                    mine.Competition.Track.Scene.Name,
                    mine.TrackTime,
                    theirs.TrackTime))
            .ToListAsync(ct);

        return HeadToHeadCalculator.Calculate(races);
    }

    public Task<int> CountRacesAsync(string cupId, Pilot pilot, DateTime? since, CancellationToken ct)
    {
        return ResultsOf(pilot, cupId, since).CountAsync(ct);
    }

    public async Task<IReadOnlyList<SuggestedRival>> SuggestRivalsAsync(string cupId, Pilot pilot, DateTime? since, CancellationToken ct)
    {
        var opponents = await (
                from mine in ResultsOf(pilot, cupId, since)
                join theirs in _db.CompetitionResults on mine.CompetitionId equals theirs.CompetitionId
                where theirs.PilotId != pilot.Id
                select new
                {
                    theirs.PilotId,
                    theirs.Pilot.Name,
                    theirs.Pilot.Country,
                    ReferenceTime = mine.TrackTime,
                    RivalTime = theirs.TrackTime
                })
            .ToListAsync(ct);

        var candidates = opponents
            .GroupBy(race => race.PilotId)
            .Select(races => new RivalCandidate(
                races.First().Name,
                races.First().Country,
                races.Select(race => ReferenceTimeCalculator.GapPercent(race.RivalTime, race.ReferenceTime)).ToList()));

        return RivalFinder.Find(candidates);
    }

    private IQueryable<CompetitionResults> ResultsOf(Pilot pilot, string cupId, DateTime? since)
    {
        return _db.CompetitionResults
            .ForCup(cupId)
            .OnClosedCompetitions()
            .StartedSince(since)
            .ForPilot(pilot.Id);
    }
}

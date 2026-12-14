using FpvBattle.Application.Features.Cups;
using FpvBattle.Application.Features.Leagues.Services;
using FpvBattle.Application.Features.PilotComparison;
using FpvBattle.Application.Features.PilotComparison.Services;
using FpvBattle.Application.Persistence;
using FpvBattle.Application.Persistence.Queries;
using FpvBattle.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FpvBattle.Web.Controllers.Api.Comparison;

[ApiController]
[Route("/api/comparison/[action]")]
public class ComparisonController : ControllerBase
{
    private readonly PilotComparisonService _comparison;
    private readonly RatingService _ratings;
    private readonly ICupService _cups;
    private readonly IApplicationDbContext _db;

    public ComparisonController(PilotComparisonService comparison, RatingService ratings, ICupService cups, IApplicationDbContext db)
    {
        _comparison = comparison;
        _ratings = ratings;
        _cups = cups;
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ComparablePilotModel>>> Pilots([FromQuery] string cupId, CancellationToken ct)
    {
        if (!_cups.CupExists(cupId))
            return NotFound($"Cup '{cupId}' was not found");

        var pilots = await _comparison.GetPilotsAsync(cupId, ct);

        return pilots.Select(pilot => pilot.ToModel()).ToList();
    }

    [HttpGet]
    public async Task<ActionResult<HeadToHeadModel>> HeadToHead(
        [FromQuery] string cupId,
        [FromQuery] string pilot,
        [FromQuery] string rival,
        CancellationToken ct,
        [FromQuery] ComparisonRange range = ComparisonRange.HalfYear)
    {
        if (!_cups.CupExists(cupId))
            return NotFound($"Cup '{cupId}' was not found");

        var reference = await _db.Pilots.FindByNameAsync(pilot);
        var opponent = await _db.Pilots.FindByNameAsync(rival);

        if (reference is null || opponent is null)
            return NotFound($"Pilot '{(reference is null ? pilot : rival)}' was not found");

        if (reference.Id == opponent.Id)
            return BadRequest("Pick two different pilots to compare");

        var since = range.StartsOn(DateTime.Today);
        var headToHead = await _comparison.CompareAsync(cupId, reference, opponent, since, ct);

        return headToHead.ToModel(
            await DescribeAsync(reference, cupId, since, ct),
            await DescribeAsync(opponent, cupId, since, ct));
    }

    [HttpGet]
    public async Task<ActionResult<List<SuggestedRivalModel>>> Rivals(
        [FromQuery] string cupId,
        [FromQuery] string pilot,
        CancellationToken ct,
        [FromQuery] ComparisonRange range = ComparisonRange.HalfYear)
    {
        if (!_cups.CupExists(cupId))
            return NotFound($"Cup '{cupId}' was not found");

        var reference = await _db.Pilots.FindByNameAsync(pilot);

        if (reference is null)
            return NotFound($"Pilot '{pilot}' was not found");

        var rivals = await _comparison.SuggestRivalsAsync(cupId, reference, range.StartsOn(DateTime.Today), ct);

        return rivals.Select(rival => rival.ToModel()).ToList();
    }

    private async Task<ComparedPilotModel> DescribeAsync(Pilot pilot, string cupId, DateTime? since, CancellationToken ct)
    {
        return new ComparedPilotModel(
            pilot.Name,
            pilot.Country,
            pilot.GetCurrentLeague(cupId),
            await _ratings.GetPilotRankAsync(cupId, pilot.Id),
            await _comparison.CountRacesAsync(cupId, pilot, since, ct));
    }
}

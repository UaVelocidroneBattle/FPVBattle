using FpvBattle.Domain;

namespace FpvBattle.Application.Persistence.Queries;

public static class CompetitionResultsQueries
{
    extension(IQueryable<CompetitionResults> results)
    {
        public IQueryable<CompetitionResults> ForCup(string cupId)
        {
            return results.Where(r => r.Competition.CupId == cupId);
        }

        public IQueryable<CompetitionResults> OnClosedCompetitions()
        {
            return results.Where(r => r.Competition.State == CompetitionState.Closed);
        }

        /// <param name="since"><c>null</c> keeps the whole history.</param>
        public IQueryable<CompetitionResults> StartedSince(DateTime? since)
        {
            return since is null
                ? results
                : results.Where(r => r.Competition.StartedOn >= since);
        }

        public IQueryable<CompetitionResults> ForPilot(int pilotId)
        {
            return results.Where(r => r.PilotId == pilotId);
        }
    }
}

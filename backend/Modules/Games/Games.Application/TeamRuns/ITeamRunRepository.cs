using Games.Domain.TeamRuns;

namespace Games.Application.TeamRuns;

public interface ITeamRunRepository
{
    Task<TeamRun?> GetByRaceAndMemberAsync(Guid raceId, Guid userId);
    Task<List<TeamRun>> GetByRaceAsync(Guid raceId);
    void Add(TeamRun run);
}

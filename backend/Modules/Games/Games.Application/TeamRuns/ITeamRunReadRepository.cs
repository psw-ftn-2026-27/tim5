using Games.Application.RacePlaying;

namespace Games.Application.TeamRuns;

public interface ITeamRunReadRepository
{
    Task<RacePlayDto?> GetPlayAsync(Guid raceId, Guid userId);
    Task<RaceRunsDto?> GetFinishedRunsAsync(Guid raceId, Guid userId);
}

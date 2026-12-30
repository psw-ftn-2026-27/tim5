using Games.Application.RacePlaying;
using Games.Contracts;

namespace Games.Application.TeamRuns;

public interface ITeamRunReadRepository
{
    Task<RacePlayDto?> GetPlayAsync(Guid raceId, Guid userId);
    Task<RaceRunsDto?> GetFinishedRunsAsync(Guid raceId, Guid userId);
    Task<List<HuntUsageDto>> GetUsageAsync(IReadOnlyCollection<Guid> huntIds);
}

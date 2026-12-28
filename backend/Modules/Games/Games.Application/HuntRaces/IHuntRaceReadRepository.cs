using Games.Application.RaceScheduling;

namespace Games.Application.HuntRaces;

public interface IHuntRaceReadRepository
{
    Task<List<RaceSummaryDto>> GetAllAsync();
    Task<RaceDto?> GetByIdAsync(Guid id);
}

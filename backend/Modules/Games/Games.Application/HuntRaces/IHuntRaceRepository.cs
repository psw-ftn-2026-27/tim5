using Games.Domain.HuntRaces;

namespace Games.Application.HuntRaces;

public interface IHuntRaceRepository
{
    Task<HuntRace?> GetByIdAsync(Guid id);
    Task<List<HuntRace>> GetByHuntAsync(Guid huntId);
    void Add(HuntRace race);
}

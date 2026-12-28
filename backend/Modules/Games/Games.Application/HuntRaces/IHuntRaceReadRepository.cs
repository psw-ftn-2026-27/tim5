using Games.Application.RaceRegistration;
using Games.Application.RaceScheduling;

namespace Games.Application.HuntRaces;

public interface IHuntRaceReadRepository
{
    Task<List<RaceSummaryDto>> GetAllAsync();
    Task<RaceDto?> GetByIdAsync(Guid id);
    Task<OpenRaceDto?> GetOpenAsync(Guid id, Guid userId);
    Task<List<JoinableRaceDto>> GetJoinableAsync(Guid userId, DateTime startsFrom, DateTime startsTo);
    Task<List<MyRaceDto>> GetMineAsync(Guid userId);
}

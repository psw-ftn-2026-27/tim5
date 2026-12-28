using Games.Application.HuntRaces;
using Games.Application.TreasureHunts;
using Shared.Domain.Exceptions;

namespace Games.Application.RaceScheduling;

public sealed class RaceSchedulingQueries
{
    private readonly IHuntRaceReadRepository _raceReadRepository;
    private readonly ITreasureHuntReadRepository _huntReadRepository;

    public RaceSchedulingQueries(IHuntRaceReadRepository raceReadRepository, ITreasureHuntReadRepository huntReadRepository)
    {
        _raceReadRepository = raceReadRepository;
        _huntReadRepository = huntReadRepository;
    }

    public Task<List<RaceSummaryDto>> GetRacesAsync()
    {
        return _raceReadRepository.GetAllAsync();
    }

    public async Task<RaceDto> GetRaceAsync(Guid raceId)
    {
        var race = await _raceReadRepository.GetByIdAsync(raceId);
        if (race is null)
        {
            throw new NotFoundException("The race no longer exists.");
        }

        return race;
    }

    public Task<List<SchedulableHuntDto>> GetSchedulableHuntsAsync()
    {
        return _huntReadRepository.GetSchedulableAsync();
    }
}

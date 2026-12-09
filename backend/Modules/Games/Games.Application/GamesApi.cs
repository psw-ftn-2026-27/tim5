using Games.Application.TreasureHunts;
using Games.Contracts;

namespace Games.Application;

public sealed class GamesApi : IGamesApi
{
    private readonly ITreasureHuntReadRepository _treasureHuntReadRepository;

    public GamesApi(ITreasureHuntReadRepository treasureHuntReadRepository)
    {
        _treasureHuntReadRepository = treasureHuntReadRepository;
    }

    // Only a published hunt can be started, so every other one cannot be bought.
    public async Task<IReadOnlyCollection<Guid>> GetUnavailableHuntsAsync(IReadOnlyCollection<Guid> huntIds)
    {
        if (huntIds.Count == 0)
        {
            return [];
        }

        return await _treasureHuntReadRepository.GetUnpublishedIdsAsync(huntIds);
    }

    // A hunt is always started at its quiz, so the quiz's location is where it starts.
    public async Task<IReadOnlyDictionary<Guid, HuntStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> huntIds)
    {
        if (huntIds.Count == 0)
        {
            return new Dictionary<Guid, HuntStartLocation>();
        }

        var startLocations = await _treasureHuntReadRepository.GetStartLocationsAsync(huntIds);
        return startLocations.ToDictionary(startLocation => startLocation.HuntId);
    }
}

using Games.Application.TeamRuns;
using Games.Application.TreasureHuntAttempts;
using Games.Application.TreasureHunts;
using Games.Contracts;

namespace Games.Application;

public sealed class GamesApi : IGamesApi
{
    private readonly ITreasureHuntReadRepository _treasureHuntReadRepository;
    private readonly ITreasureHuntAttemptReadRepository _attemptReadRepository;
    private readonly ITeamRunReadRepository _teamRunReadRepository;

    public GamesApi(
        ITreasureHuntReadRepository treasureHuntReadRepository,
        ITreasureHuntAttemptReadRepository attemptReadRepository,
        ITeamRunReadRepository teamRunReadRepository)
    {
        _treasureHuntReadRepository = treasureHuntReadRepository;
        _attemptReadRepository = attemptReadRepository;
        _teamRunReadRepository = teamRunReadRepository;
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

    // A user who played a hunt both alone and in a race gives one row, completed if either way was completed.
    public async Task<IReadOnlyList<HuntUsageDto>> GetHuntUsageAsync(IReadOnlyCollection<Guid> huntIds)
    {
        if (huntIds.Count == 0)
        {
            return [];
        }

        var fromAttempts = await _attemptReadRepository.GetUsageAsync(huntIds);
        var fromRaces = await _teamRunReadRepository.GetUsageAsync(huntIds);

        return fromAttempts
            .Concat(fromRaces)
            .GroupBy(usage => new { usage.HuntId, usage.UserId })
            .Select(usages => new HuntUsageDto(usages.Key.HuntId, usages.Key.UserId, usages.Any(usage => usage.Completed)))
            .ToList();
    }
}

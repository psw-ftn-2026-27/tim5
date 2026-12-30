namespace Games.Contracts;

public interface IGamesApi
{
    Task<IReadOnlyCollection<Guid>> GetUnavailableHuntsAsync(IReadOnlyCollection<Guid> huntIds);
    Task<IReadOnlyDictionary<Guid, HuntStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> huntIds);

    // One row for each user who started one of the requested hunts, alone or with a team in a race.
    Task<IReadOnlyList<HuntUsageDto>> GetHuntUsageAsync(IReadOnlyCollection<Guid> huntIds);
}

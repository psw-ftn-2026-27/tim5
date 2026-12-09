namespace Games.Contracts;

public interface IGamesApi
{
    Task<IReadOnlyCollection<Guid>> GetUnavailableHuntsAsync(IReadOnlyCollection<Guid> huntIds);
    Task<IReadOnlyDictionary<Guid, HuntStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> huntIds);
}

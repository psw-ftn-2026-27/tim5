namespace Exploration.Contracts;

public interface IExplorationApi
{
    Task<UserPositionDto?> GetCurrentPositionAsync(Guid userId);
    Task<IReadOnlyCollection<Guid>> GetPublishedAsync(IReadOnlyCollection<Guid> tourIds);
    Task<IReadOnlyCollection<Guid>> GetUnavailableToursAsync(IReadOnlyCollection<Guid> tourIds);
    Task<IReadOnlyDictionary<Guid, TourStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> tourIds);
}

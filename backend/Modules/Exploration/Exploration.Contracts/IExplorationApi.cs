namespace Exploration.Contracts;

public interface IExplorationApi
{
    Task<UserPositionDto?> GetCurrentPositionAsync(Guid userId);
    Task<IReadOnlyCollection<Guid>> GetPublishedAsync(IReadOnlyCollection<Guid> tourIds);
    Task<IReadOnlyCollection<Guid>> GetUnavailableToursAsync(IReadOnlyCollection<Guid> tourIds);
    Task<IReadOnlyDictionary<Guid, TourStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> tourIds);

    // One row for each tourist who started one of the requested tours, in any state of the execution.
    Task<IReadOnlyList<TourUsageDto>> GetTourUsageAsync(IReadOnlyCollection<Guid> tourIds);
}

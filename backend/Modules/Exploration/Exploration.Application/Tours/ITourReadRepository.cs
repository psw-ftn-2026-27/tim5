using Exploration.Contracts;

namespace Exploration.Application.Tours;

public interface ITourReadRepository
{
    Task<List<Guid>> GetPublishedIdsAsync(IReadOnlyCollection<Guid> tourIds);
    Task<List<Guid>> GetArchivedIdsAsync(IReadOnlyCollection<Guid> tourIds);
    Task<List<TourStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> tourIds);
}

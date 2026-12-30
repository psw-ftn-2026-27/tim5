using Exploration.Domain.LocationSearches;

namespace Exploration.Application.LocationSearches;

public interface ILocationSearchRepository
{
    Task<LocationSearch?> GetLastByExplorerAsync(Guid explorerId);
    Task<List<LocationSearch>> GetInBoundsAsync(GeoBounds bounds, Period period);
    void Add(LocationSearch search);
}

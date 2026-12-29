using Exploration.Domain.LocationSearches;

namespace Exploration.Application.LocationSearches;

public interface ILocationSearchRepository
{
    Task<LocationSearch?> GetLastByExplorerAsync(Guid explorerId);
    void Add(LocationSearch search);
}

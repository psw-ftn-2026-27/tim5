using Exploration.Application.LocationSearches;
using Exploration.Domain.LocationSearches;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.LocationSearches;

internal sealed class LocationSearchRepository : ILocationSearchRepository
{
    private readonly ExplorationDbContext _dbContext;

    public LocationSearchRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<LocationSearch?> GetLastByExplorerAsync(Guid explorerId)
    {
        return _dbContext.LocationSearches
            .Where(search => search.ExplorerId == explorerId)
            .OrderByDescending(search => search.SearchedAt)
            .FirstOrDefaultAsync();
    }

    public void Add(LocationSearch search)
    {
        _dbContext.LocationSearches.Add(search);
    }
}

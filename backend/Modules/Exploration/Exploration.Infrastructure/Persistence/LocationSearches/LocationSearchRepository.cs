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

    // Every edge of the bounds is included, so a search on an edge between zones is returned for both.
    public Task<List<LocationSearch>> GetInBoundsAsync(GeoBounds bounds, Period period)
    {
        var from = period.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var to = period.To.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        return _dbContext.LocationSearches
            .Where(search => search.SearchedAt >= from && search.SearchedAt <= to)
            .Where(search => search.Area.Center.Latitude >= bounds.MinLatitude && search.Area.Center.Latitude <= bounds.MaxLatitude)
            .Where(search => search.Area.Center.Longitude >= bounds.MinLongitude && search.Area.Center.Longitude <= bounds.MaxLongitude)
            .ToListAsync();
    }

    public void Add(LocationSearch search)
    {
        _dbContext.LocationSearches.Add(search);
    }
}

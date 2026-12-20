using Exploration.Application.Tours;
using Exploration.Contracts;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Tours;

internal sealed class TourReadRepository : ITourReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Guid>> GetPublishedIdsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        return _dbContext.Tours
            .Where(tour => tourIds.Contains(tour.Id) && tour.Status == TourStatus.Published)
            .Select(tour => tour.Id)
            .ToListAsync();
    }

    public Task<List<Guid>> GetArchivedIdsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        return _dbContext.Tours
            .Where(tour => tourIds.Contains(tour.Id) && tour.Status == TourStatus.Archived)
            .Select(tour => tour.Id)
            .ToListAsync();
    }

    public Task<List<TourStartLocation>> GetStartLocationsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        return _dbContext.Tours
            .Where(tour => tourIds.Contains(tour.Id))
            .SelectMany(tour => tour.KeyPoints
                .OrderBy(keyPoint => keyPoint.Order)
                .Take(1)
                .Select(keyPoint => new TourStartLocation(tour.Id, keyPoint.Location.Latitude, keyPoint.Location.Longitude)))
            .ToListAsync();
    }
}

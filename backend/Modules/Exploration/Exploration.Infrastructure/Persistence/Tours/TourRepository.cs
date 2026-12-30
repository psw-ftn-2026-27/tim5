using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;

namespace Exploration.Infrastructure.Persistence.Tours;

internal sealed class TourRepository : ITourRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Tour?> GetByIdAsync(Guid id)
    {
        return _dbContext.Tours.FirstOrDefaultAsync(tour => tour.Id == id);
    }

    public Task<List<Tour>> GetByIdsAsync(IReadOnlyCollection<Guid> ids)
    {
        return _dbContext.Tours.Where(tour => ids.Contains(tour.Id)).ToListAsync();
    }

    // Tours published in the period with any key point in the bounds, whatever their status now; the edges
    // of the bounds are included.
    public Task<List<Tour>> GetInBoundsAsync(GeoBounds bounds, Period period)
    {
        var from = period.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var to = period.To.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        return _dbContext.Tours
            .Where(tour => tour.PublishedAt >= from && tour.PublishedAt <= to)
            .Where(tour => tour.KeyPoints.Any(keyPoint =>
                keyPoint.Location.Latitude >= bounds.MinLatitude && keyPoint.Location.Latitude <= bounds.MaxLatitude
                && keyPoint.Location.Longitude >= bounds.MinLongitude && keyPoint.Location.Longitude <= bounds.MaxLongitude))
            .ToListAsync();
    }

    public void Add(Tour tour)
    {
        _dbContext.Tours.Add(tour);
    }
}

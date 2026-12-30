using Exploration.Application.TourBrowsing;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Exploration.Infrastructure.Persistence.Tours;

internal sealed class TourSearchReadRepository : ITourSearchReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourSearchReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PageResult<TourDto>> GetPublishedAsync(TourSearchCriteriaDto criteria, int page, int pageSize)
    {
        var published = _dbContext.Tours.Where(tour => tour.Status == TourStatus.Published);
        var matching = Sort(Filter(published, criteria), criteria.Sort);

        var totalCount = await matching.CountAsync();
        var items = await TourDtoProjection.ProjectToDtos(matching)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<TourDto>(items, totalCount);
    }

    public async Task<List<Guid>> GetPublishedIdsAsync(TourSearchCriteriaDto criteria, SearchArea? area)
    {
        var published = _dbContext.Tours.Where(tour => tour.Status == TourStatus.Published);
        var tourIds = await Sort(Filter(published, criteria), criteria.Sort)
            .Select(tour => tour.Id)
            .ToListAsync();
        if (area is null)
        {
            return tourIds;
        }

        var insideIds = await GetIdsStartingInsideAsync(tourIds, area);
        return tourIds.Where(insideIds.Contains).ToList();
    }

    public Task<List<TourDto>> GetByIdsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        var tours = _dbContext.Tours.Where(tour => tourIds.Contains(tour.Id));

        return TourDtoProjection.ProjectToDtos(tours).ToListAsync();
    }

    // A tour starts inside the area when its first key point is no farther from the center than the
    // radius, the boundary included. The distance is the domain's, so it is computed after loading.
    private async Task<HashSet<Guid>> GetIdsStartingInsideAsync(List<Guid> tourIds, SearchArea area)
    {
        var starts = await _dbContext.Tours
            .Where(tour => tourIds.Contains(tour.Id))
            .SelectMany(tour => tour.KeyPoints
                .OrderBy(keyPoint => keyPoint.Order)
                .Take(1)
                .Select(keyPoint => new { TourId = tour.Id, keyPoint.Location.Latitude, keyPoint.Location.Longitude }))
            .ToListAsync();

        return starts
            .Where(start => area.Center.DistanceTo(new Location(start.Latitude, start.Longitude)) / 1000 <= area.RadiusInKm)
            .Select(start => start.TourId)
            .ToHashSet();
    }

    private static IQueryable<Tour> Filter(IQueryable<Tour> tours, TourSearchCriteriaDto criteria)
    {
        if (!string.IsNullOrWhiteSpace(criteria.Name))
        {
            var name = criteria.Name.Trim().ToLower();
            tours = tours.Where(tour => tour.Name.ToLower().Contains(name));
        }
        if (criteria.Difficulties is { Count: > 0 })
        {
            var difficulties = criteria.Difficulties;
            tours = tours.Where(tour => difficulties.Contains(tour.Difficulty));
        }
        if (criteria.Tags is { Count: > 0 })
        {
            var tags = criteria.Tags.Select(tag => tag.Trim().ToLower()).ToList();
            tours = tours.Where(tour => tour.Tags.Any(tag => tags.Contains(tag.ToLower())));
        }
        if (criteria.Transports is { Count: > 0 })
        {
            var transports = criteria.Transports;
            tours = tours.Where(tour => tour.TransportTimes.Any(time => transports.Contains(time.Transport)));
        }
        return tours;
    }

    private static IQueryable<Tour> Sort(IQueryable<Tour> tours, TourSortOrder sort)
    {
        // Difficulty is stored as text, so the order Easy < Moderate < Hard is spelled out here.
        // Price sorts fall through to newest first; the price order is applied in TourBrowsingQueries.
        return sort switch
        {
            TourSortOrder.DifficultyAscending => tours
                .OrderBy(tour => tour.Difficulty == TourDifficulty.Easy ? 0 : tour.Difficulty == TourDifficulty.Moderate ? 1 : 2)
                .ThenByDescending(tour => tour.PublishedAt),
            TourSortOrder.DifficultyDescending => tours
                .OrderByDescending(tour => tour.Difficulty == TourDifficulty.Easy ? 0 : tour.Difficulty == TourDifficulty.Moderate ? 1 : 2)
                .ThenByDescending(tour => tour.PublishedAt),
            _ => tours.OrderByDescending(tour => tour.PublishedAt)
        };
    }
}

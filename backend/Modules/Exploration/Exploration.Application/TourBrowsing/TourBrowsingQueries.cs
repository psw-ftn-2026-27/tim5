using Exploration.Application.Tours;
using Exploration.Contracts;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Payment.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourBrowsing;

public sealed class TourBrowsingQueries
{
    private readonly ITourSearchReadRepository _tourSearchReadRepository;
    private readonly ITourPreviewReadRepository _tourPreviewReadRepository;
    private readonly ITourReadRepository _tourReadRepository;
    private readonly IPaymentApi _paymentApi;

    public TourBrowsingQueries(
        ITourSearchReadRepository tourSearchReadRepository,
        ITourPreviewReadRepository tourPreviewReadRepository,
        ITourReadRepository tourReadRepository,
        IPaymentApi paymentApi)
    {
        _tourSearchReadRepository = tourSearchReadRepository;
        _tourPreviewReadRepository = tourPreviewReadRepository;
        _tourReadRepository = tourReadRepository;
        _paymentApi = paymentApi;
    }

    public async Task<PageResult<PublishedTourDto>> GetPublishedAsync(TourSearchCriteriaDto criteria, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var area = ToSearchArea(criteria);

        if (!SearchesByPrice(criteria) && area is null)
        {
            return await GetPageThenPricesAsync(criteria, page, pageSize);
        }
        return await GetPricesThenPageAsync(criteria, area, page, pageSize);
    }

    // An archived tour stays visible to a tourist who bought it, so they can still start it. An execution
    // left without activity for longer than the limit does not count as active.
    public async Task<TourPreviewDto> GetTourPreviewAsync(Guid tourId, Guid userId)
    {
        var isPurchased = await _paymentApi.HasPurchasedAsync(userId, tourId);
        var preview = await _tourPreviewReadRepository.GetPreviewAsync(tourId, userId, isPurchased, DateTime.UtcNow);
        if (preview is null)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }

        return preview;
    }

    // Nothing in the search depends on price or location, so prices are needed only for the shown page.
    private async Task<PageResult<PublishedTourDto>> GetPageThenPricesAsync(TourSearchCriteriaDto criteria, int page, int pageSize)
    {
        var tours = await _tourSearchReadRepository.GetPublishedAsync(criteria, page, pageSize);
        var pageIds = tours.Items.Select(tour => tour.Id).ToList();
        var prices = await _paymentApi.GetTourPricesAsync(pageIds);
        var startLocations = await _tourReadRepository.GetStartLocationsAsync(pageIds);

        var items = tours.Items.Select(tour => ToPublishedTour(tour, prices, startLocations)).ToList();
        return new PageResult<PublishedTourDto>(items, tours.TotalCount);
    }

    // Price and location filtering and price sorting cover every matching tour, so the page is cut only after them.
    private async Task<PageResult<PublishedTourDto>> GetPricesThenPageAsync(TourSearchCriteriaDto criteria, SearchArea? area, int page, int pageSize)
    {
        var tourIds = await _tourSearchReadRepository.GetPublishedIdsAsync(criteria, area);
        var prices = await _paymentApi.GetTourPricesAsync(tourIds);

        var matchingIds = SortByPrice(FilterByPrice(tourIds, prices, criteria), prices, criteria.Sort);
        var pageIds = matchingIds.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        var tours = await _tourSearchReadRepository.GetByIdsAsync(pageIds);
        var startLocations = await _tourReadRepository.GetStartLocationsAsync(pageIds);

        var items = pageIds
            .Select(id => ToPublishedTour(tours.Single(tour => tour.Id == id), prices, startLocations))
            .ToList();
        return new PageResult<PublishedTourDto>(items, matchingIds.Count);
    }

    // A chosen point builds the area, which rejects a radius that is missing or not greater than 0.
    private static SearchArea? ToSearchArea(TourSearchCriteriaDto criteria)
    {
        if (criteria.Latitude is null || criteria.Longitude is null)
        {
            return null;
        }

        return new SearchArea(new Location(criteria.Latitude.Value, criteria.Longitude.Value), criteria.RadiusInKm ?? 0);
    }

    private static bool SearchesByPrice(TourSearchCriteriaDto criteria)
    {
        return criteria.MinPrice is not null
            || criteria.MaxPrice is not null
            || criteria.Sort is TourSortOrder.PriceAscending or TourSortOrder.PriceDescending;
    }

    // With a price range chosen, a tour without a price is left out; bounds are inclusive.
    private static List<Guid> FilterByPrice(List<Guid> tourIds, IReadOnlyDictionary<Guid, int> prices, TourSearchCriteriaDto criteria)
    {
        if (criteria.MinPrice is null && criteria.MaxPrice is null)
        {
            return tourIds;
        }

        return tourIds
            .Where(id => prices.ContainsKey(id))
            .Where(id => criteria.MinPrice is null || prices[id] >= criteria.MinPrice)
            .Where(id => criteria.MaxPrice is null || prices[id] <= criteria.MaxPrice)
            .ToList();
    }

    // Tours without a price go last in both directions. OrderBy is stable, so tours of the
    // same price keep the order they arrived in, newest published first.
    private static List<Guid> SortByPrice(List<Guid> tourIds, IReadOnlyDictionary<Guid, int> prices, TourSortOrder sort)
    {
        var priced = tourIds.Where(id => prices.ContainsKey(id));
        var unpriced = tourIds.Where(id => !prices.ContainsKey(id));

        return sort switch
        {
            TourSortOrder.PriceAscending => priced.OrderBy(id => prices[id]).Concat(unpriced).ToList(),
            TourSortOrder.PriceDescending => priced.OrderByDescending(id => prices[id]).Concat(unpriced).ToList(),
            _ => tourIds
        };
    }

    private static PublishedTourDto ToPublishedTour(TourDto tour, IReadOnlyDictionary<Guid, int> prices, List<TourStartLocation> startLocations)
    {
        int? price = prices.TryGetValue(tour.Id, out var amount) ? amount : null;
        var start = startLocations.FirstOrDefault(location => location.TourId == tour.Id);

        return new PublishedTourDto(
            tour.Id,
            tour.AuthorId,
            tour.Name,
            tour.Description,
            tour.Difficulty,
            tour.Tags,
            tour.Status,
            tour.PublishedAt,
            tour.ArchivedAt,
            tour.RecommendedGroupSize,
            tour.TransportTimes,
            price,
            start is null ? null : new LocationDto(start.Latitude, start.Longitude));
    }
}

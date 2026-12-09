using Exploration.Contracts;
using Games.Contracts;
using Payment.Application.Bundles;
using Payment.Domain.BundleSearch;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Application.BundleBrowsing;

public sealed class BundleBrowsingQueries
{
    private readonly IBundleReadRepository _bundleReadRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;

    public BundleBrowsingQueries(IBundleReadRepository bundleReadRepository, IExplorationApi explorationApi, IGamesApi gamesApi)
    {
        _bundleReadRepository = bundleReadRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
    }

    // The area filter needs other modules' locations and the sort covers every match, so the page is cut last.
    public async Task<PageResult<OfferedBundleDto>> SearchBundlesAsync(BundleSearchCriteriaDto criteria, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var area = ToSearchArea(criteria);

        var bundles = await _bundleReadRepository.GetPublishedByNameAsync(criteria.Name);
        if (area is not null)
        {
            bundles = await KeepStartingInAsync(bundles, area);
        }

        var sorted = criteria.Sort == BundleSortOrder.PriceDescending
            ? bundles.OrderByDescending(bundle => bundle.Price)
            : bundles.OrderBy(bundle => bundle.Price);
        var items = sorted.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return new PageResult<OfferedBundleDto>(items, bundles.Count);
    }

    private static SearchArea? ToSearchArea(BundleSearchCriteriaDto criteria)
    {
        if (criteria.Latitude is null && criteria.Longitude is null && criteria.RadiusKm is null)
        {
            return null;
        }

        if (criteria.Latitude is null || criteria.Longitude is null || criteria.RadiusKm is null)
        {
            throw new DomainException("A search area needs a latitude, a longitude and a radius.");
        }

        return new SearchArea(new Location(criteria.Latitude.Value, criteria.Longitude.Value), criteria.RadiusKm.Value);
    }

    // A bundle stays when at least one of its products starts inside the area.
    private async Task<IReadOnlyList<OfferedBundleDto>> KeepStartingInAsync(IReadOnlyList<OfferedBundleDto> bundles, SearchArea area)
    {
        var productIds = bundles.SelectMany(bundle => bundle.Products).Select(product => product.ProductId).Distinct().ToList();
        var tourStarts = await _explorationApi.GetStartLocationsAsync(productIds);
        var huntStarts = await _gamesApi.GetStartLocationsAsync(productIds);

        var starts = new Dictionary<Guid, Location>();
        foreach (var tour in tourStarts.Values)
        {
            starts[tour.TourId] = new Location(tour.Latitude, tour.Longitude);
        }
        foreach (var hunt in huntStarts.Values)
        {
            starts[hunt.HuntId] = new Location(hunt.Latitude, hunt.Longitude);
        }

        return bundles
            .Where(bundle => bundle.Products.Any(product =>
                starts.TryGetValue(product.ProductId, out var start) && area.Contains(start)))
            .ToList();
    }
}

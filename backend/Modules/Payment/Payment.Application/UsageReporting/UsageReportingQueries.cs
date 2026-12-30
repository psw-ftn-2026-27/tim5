using Exploration.Contracts;
using Games.Contracts;
using Payment.Application.Bundles;
using Payment.Application.Products;
using Payment.Application.PurchasedBundles;
using Payment.Application.PurchaseTokens;
using Payment.Domain.Usage;

namespace Payment.Application.UsageReporting;

public sealed class UsageReportingQueries
{
    private readonly IProductReadRepository _productReadRepository;
    private readonly IPurchaseTokenReadRepository _purchaseTokenReadRepository;
    private readonly IBundleReadRepository _bundleReadRepository;
    private readonly IPurchasedBundleReadRepository _purchasedBundleReadRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;
    private readonly UsageSummarizer _usageSummarizer;

    public UsageReportingQueries(
        IProductReadRepository productReadRepository,
        IPurchaseTokenReadRepository purchaseTokenReadRepository,
        IBundleReadRepository bundleReadRepository,
        IPurchasedBundleReadRepository purchasedBundleReadRepository,
        IExplorationApi explorationApi,
        IGamesApi gamesApi,
        UsageSummarizer usageSummarizer)
    {
        _productReadRepository = productReadRepository;
        _purchaseTokenReadRepository = purchaseTokenReadRepository;
        _bundleReadRepository = bundleReadRepository;
        _purchasedBundleReadRepository = purchasedBundleReadRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
        _usageSummarizer = usageSummarizer;
    }

    // Payment does not tell tours from hunts: both contracts are asked about all the author's products.
    public async Task<UsageOverviewDto> GetUsageOverviewAsync(Guid authorId)
    {
        var products = await _productReadRepository.GetUsageProductsAsync(authorId);
        var bundles = await _bundleReadRepository.GetUsageBundlesAsync(authorId);
        var productIds = products.Select(product => product.EntityId).ToList();
        var productBuyers = (await _purchaseTokenReadRepository.GetBuyersAsync(productIds)).ToLookup(buyer => buyer.ItemId);
        var bundleBuyers = (await _purchasedBundleReadRepository.GetBuyersAsync(bundles.Select(bundle => bundle.BundleId).ToList()))
            .ToLookup(buyer => buyer.ItemId);
        var tourUsage = await _explorationApi.GetTourUsageAsync(productIds);
        var huntUsage = await _gamesApi.GetHuntUsageAsync(productIds);

        var records = tourUsage
            .Select(usage => new UsageRecord(usage.TourId, usage.TouristId, usage.Completed, usage.Rating))
            .Concat(huntUsage.Select(usage => new UsageRecord(usage.HuntId, usage.UserId, usage.Completed, null)))
            .ToList();
        var summary = _usageSummarizer.Summarize(
            products
                .Select(product => new ProductBuyers(
                    product.EntityId, productBuyers[product.EntityId].Select(buyer => buyer.TouristId).ToList()))
                .ToList(),
            bundles
                .Select(bundle => new BundleBuyers(
                    bundle.BundleId, bundle.ProductIds, bundleBuyers[bundle.BundleId].Select(buyer => buyer.TouristId).ToList()))
                .ToList(),
            records);

        var productsById = products.ToDictionary(product => product.EntityId);
        var bundleNames = bundles.ToDictionary(bundle => bundle.BundleId, bundle => bundle.Name);
        return new UsageOverviewDto(
            summary.Products
                .Select(usage => new ProductUsageDto(
                    usage.EntityId,
                    productsById[usage.EntityId].Name,
                    productsById[usage.EntityId].Price,
                    usage.BuyerCount,
                    usage.StartedPercentage,
                    usage.CompletedPercentage,
                    usage.AverageRating))
                .ToList(),
            summary.Bundles
                .Select(usage => new BundleUsageDto(
                    usage.BundleId,
                    bundleNames[usage.BundleId],
                    usage.BuyerCount,
                    usage.CompletedAllCount,
                    usage.CompletedSomeCount,
                    usage.CompletedNoneCount))
                .ToList(),
            summary.HighlightedProducts
                .Select(usage => new HighlightedProductDto(
                    usage.EntityId, productsById[usage.EntityId].Name, usage.BuyerCount, usage.NotStartedPercentage))
                .ToList());
    }
}

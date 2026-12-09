using Payment.Application.Listing;
using Payment.Application.Purchasing;
using Payment.Contracts;

namespace Payment.Application;

public sealed class PaymentApi : IPaymentApi
{
    private readonly ListingService _listingService;
    private readonly ListingQueries _listingQueries;
    private readonly PurchasingQueries _purchasingQueries;

    public PaymentApi(ListingService listingService, ListingQueries listingQueries, PurchasingQueries purchasingQueries)
    {
        _listingService = listingService;
        _listingQueries = listingQueries;
        _purchasingQueries = purchasingQueries;
    }

    public Task ListProductAsync(Guid entityId, string name, Guid ownerId, int price)
    {
        return _listingService.ListAsync(entityId, name, ownerId, price);
    }

    public Task ArchiveProductAsync(Guid entityId)
    {
        return _listingService.ArchiveAsync(entityId);
    }

    public Task<IReadOnlyDictionary<Guid, int>> GetTourPricesAsync(IReadOnlyCollection<Guid> tourIds)
    {
        return _listingQueries.GetTourPricesAsync(tourIds);
    }

    public async Task<IReadOnlyDictionary<Guid, TourPriceDto>> GetTourPriceDetailsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        var details = await _listingQueries.GetTourPriceDetailsAsync(tourIds);
        return details.ToDictionary(
            pair => pair.Key,
            pair => new TourPriceDto(pair.Value.FullPrice, pair.Value.DiscountedPrice, pair.Value.DiscountPercentage));
    }

    public Task<bool> HasPurchasedAsync(Guid touristId, Guid tourId)
    {
        return _purchasingQueries.HasPurchasedAsync(touristId, tourId);
    }
}

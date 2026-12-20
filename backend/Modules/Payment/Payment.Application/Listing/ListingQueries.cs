using Payment.Application.Products;
using Payment.Domain.Discounts;
using Payment.Domain.Products;

namespace Payment.Application.Listing;

public sealed class ListingQueries
{
    private readonly IProductReadRepository _productReadRepository;

    public ListingQueries(IProductReadRepository productReadRepository)
    {
        _productReadRepository = productReadRepository;
    }

    public async Task<IReadOnlyDictionary<Guid, int>> GetTourPricesAsync(IReadOnlyCollection<Guid> tourIds)
    {
        return await _productReadRepository.GetPricesAsync(tourIds);
    }

    public async Task<IReadOnlyDictionary<Guid, TourPriceDetailsDto>> GetTourPriceDetailsAsync(IReadOnlyCollection<Guid> tourIds)
    {
        var items = await _productReadRepository.GetPriceDetailsAsync(tourIds);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return items.ToDictionary(item => item.EntityId, item => ToPriceDetails(item, today));
    }

    public async Task<IReadOnlyList<MyProductDto>> GetMyProductsAsync(Guid ownerId)
    {
        return await _productReadRepository.GetMyProductsAsync(ownerId);
    }

    private static TourPriceDetailsDto ToPriceDetails(ProductPriceReadItemDto item, DateOnly today)
    {
        var activeDiscount = item.Discounts.FirstOrDefault(discount =>
            Discount.GetState(discount.StartDate, discount.EndDate, discount.EndedEarlyAt, today) == DiscountState.Active);
        if (activeDiscount is null)
        {
            return new TourPriceDetailsDto(item.FullPrice, null, null);
        }

        var discountedPrice = Discount.GetCurrentPrice(
            new Price(item.FullPrice),
            new DiscountPercentage(activeDiscount.Percentage),
            activeDiscount.StartDate,
            activeDiscount.EndDate,
            activeDiscount.EndedEarlyAt,
            today);
        return new TourPriceDetailsDto(item.FullPrice, discountedPrice.Value, activeDiscount.Percentage);
    }
}

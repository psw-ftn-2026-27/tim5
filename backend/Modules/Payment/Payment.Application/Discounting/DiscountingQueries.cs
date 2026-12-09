using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Application.TourPurchaseTokens;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;

namespace Payment.Application.Discounting;

public sealed class DiscountingQueries
{
    private readonly IDiscountReadRepository _discountReadRepository;
    private readonly IProductReadRepository _productReadRepository;
    private readonly ITourPurchaseTokenReadRepository _tourPurchaseTokenReadRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly DiscountComparisonPeriods _discountComparisonPeriods;

    public DiscountingQueries(
        IDiscountReadRepository discountReadRepository,
        IProductReadRepository productReadRepository,
        ITourPurchaseTokenReadRepository tourPurchaseTokenReadRepository,
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        DiscountComparisonPeriods discountComparisonPeriods)
    {
        _discountReadRepository = discountReadRepository;
        _productReadRepository = productReadRepository;
        _tourPurchaseTokenReadRepository = tourPurchaseTokenReadRepository;
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _discountComparisonPeriods = discountComparisonPeriods;
    }

    public async Task<IReadOnlyList<DiscountDto>> GetMyDiscountsAsync(Guid ownerId)
    {
        var items = await _discountReadRepository.GetByOwnerAsync(ownerId);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return items.Select(item => new DiscountDto(
            item.Id,
            item.Products,
            item.Percentage,
            item.StartDate,
            item.EndDate,
            Discount.GetState(item.StartDate, item.EndDate, item.EndedEarlyAt, today))).ToList();
    }

    public async Task<IReadOnlyList<DiscountableProductDto>> GetDiscountableProductsAsync(Guid ownerId)
    {
        return await _productReadRepository.GetDiscountableProductsAsync(ownerId);
    }

    public async Task<DiscountResultsDto> GetDiscountResultsAsync(Guid ownerId, Guid discountId)
    {
        var discount = await _discountRepository.GetByIdForOwnerAsync(discountId, ownerId)
            ?? throw new NotFoundException("The discount does not exist.");
        var otherDiscounts = await _discountRepository.GetByProductsAsync(discount.ProductIds);
        var products = await _productRepository.GetByEntitiesAsync(discount.ProductIds);

        var periods = _discountComparisonPeriods.GetPeriods(
            discount,
            otherDiscounts,
            products.ToDictionary(product => product.EntityId, product => product.ListedAt),
            DateOnly.FromDateTime(DateTime.UtcNow));

        var rows = new List<DiscountProductResultDto>();
        foreach (var period in periods)
        {
            var salesBefore = await _tourPurchaseTokenReadRepository.CountPurchasesAsync(
                period.ProductId, period.Before.Start, period.Before.End);
            var salesDuring = await _tourPurchaseTokenReadRepository.CountPurchasesAsync(
                period.ProductId, period.During.Start, period.During.End);
            rows.Add(new DiscountProductResultDto(
                period.ProductId,
                products.Single(product => product.EntityId == period.ProductId).Name,
                salesBefore,
                period.Before.Days,
                salesDuring,
                period.During.Days,
                period.IsBeforeShorter));
        }

        var actualPeriod = discount.GetActualPeriod();
        return new DiscountResultsDto(
            discount.Percentage.Value,
            actualPeriod.Start,
            actualPeriod.End,
            discount.EndedEarlyAt is not null,
            rows,
            rows.Sum(row => row.SalesBefore),
            rows.Sum(row => row.SalesDuring),
            rows.Any(row => row.IsBeforeShorter));
    }
}

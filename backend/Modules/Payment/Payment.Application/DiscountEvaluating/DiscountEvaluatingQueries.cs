using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Application.TourPurchaseTokens;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;

namespace Payment.Application.DiscountEvaluating;

public sealed class DiscountEvaluatingQueries
{
    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly ITourPurchaseTokenReadRepository _tourPurchaseTokenReadRepository;
    private readonly DiscountComparisonPeriods _discountComparisonPeriods;

    public DiscountEvaluatingQueries(
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        ITourPurchaseTokenReadRepository tourPurchaseTokenReadRepository,
        DiscountComparisonPeriods discountComparisonPeriods)
    {
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _tourPurchaseTokenReadRepository = tourPurchaseTokenReadRepository;
        _discountComparisonPeriods = discountComparisonPeriods;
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

        var purchasePeriods = periods
            .SelectMany(period => new[]
            {
                new PurchasePeriodDto(period.ProductId, period.Before.Start, period.Before.End),
                new PurchasePeriodDto(period.ProductId, period.During.Start, period.During.End)
            })
            .ToList();
        var counts = await _tourPurchaseTokenReadRepository.CountPurchasesAsync(purchasePeriods);

        var rows = CreateRows(periods, products, counts);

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

    // The counts come in the order the periods were asked for: before, then during, for each product.
    private static List<DiscountProductResultDto> CreateRows(
        IReadOnlyList<ProductComparisonPeriods> periods,
        IReadOnlyList<Product> products,
        IReadOnlyList<int> counts)
    {
        var rows = new List<DiscountProductResultDto>();
        for (var i = 0; i < periods.Count; i++)
        {
            var period = periods[i];
            rows.Add(new DiscountProductResultDto(
                period.ProductId,
                products.Single(product => product.EntityId == period.ProductId).Name,
                counts[2 * i],
                period.Before.Days,
                counts[2 * i + 1],
                period.During.Days,
                period.IsBeforeShorter));
        }

        return rows;
    }
}

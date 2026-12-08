using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Domain.Discounts;

namespace Payment.Application.Discounting;

public sealed class DiscountingQueries
{
    private readonly IDiscountReadRepository _discountReadRepository;
    private readonly IProductReadRepository _productReadRepository;

    public DiscountingQueries(IDiscountReadRepository discountReadRepository, IProductReadRepository productReadRepository)
    {
        _discountReadRepository = discountReadRepository;
        _productReadRepository = productReadRepository;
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
}

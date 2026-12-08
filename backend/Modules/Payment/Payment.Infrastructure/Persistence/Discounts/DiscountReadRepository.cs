using Microsoft.EntityFrameworkCore;
using Payment.Application.Discounting;
using Payment.Application.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal sealed class DiscountReadRepository : IDiscountReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public DiscountReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<DiscountReadItemDto>> GetByOwnerAsync(Guid ownerId)
    {
        var discounts = await _dbContext.Discounts
            .Where(discount => discount.OwnerId == ownerId)
            .OrderByDescending(discount => discount.Period.StartDate)
            .Select(discount => new
            {
                discount.Id,
                discount.ProductIds,
                Percentage = discount.Percentage.Value,
                discount.Period.StartDate,
                discount.Period.EndDate,
                discount.EndedEarlyAt
            })
            .ToListAsync();

        var productIds = discounts.SelectMany(discount => discount.ProductIds).Distinct().ToList();
        var productNames = await _dbContext.Products
            .Where(product => productIds.Contains(product.EntityId))
            .ToDictionaryAsync(product => product.EntityId, product => product.Name);

        return discounts.Select(discount => new DiscountReadItemDto(
            discount.Id,
            discount.ProductIds.Select(productId => new DiscountProductDto(productId, productNames[productId])).ToList(),
            discount.Percentage,
            discount.StartDate,
            discount.EndDate,
            discount.EndedEarlyAt)).ToList();
    }
}

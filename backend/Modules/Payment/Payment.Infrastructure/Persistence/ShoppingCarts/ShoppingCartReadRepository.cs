using Microsoft.EntityFrameworkCore;
using Payment.Application.ShoppingCarts;

namespace Payment.Infrastructure.Persistence.ShoppingCarts;

internal sealed class ShoppingCartReadRepository : IShoppingCartReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public ShoppingCartReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<CartItemReadItemDto>> GetItemsByTouristAsync(Guid touristId)
    {
        return await _dbContext.ShoppingCarts
            .Where(cart => cart.TouristId == touristId)
            .SelectMany(cart => cart.Items)
            .Select(item => new CartItemReadItemDto(item.EntityId, item.Name))
            .ToListAsync();
    }
}

using Payment.Domain.ShoppingCarts;

namespace Payment.Application.ShoppingCarts;

public interface IShoppingCartRepository
{
    Task<ShoppingCart?> GetByTouristAsync(Guid touristId);
    Task<List<ShoppingCart>> GetContainingProductsAsync(IReadOnlyCollection<Guid> entityIds);
    void Add(ShoppingCart cart);
}

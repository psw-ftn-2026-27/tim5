namespace Payment.Application.ShoppingCarts;

public interface IShoppingCartReadRepository
{
    Task<IReadOnlyList<CartItemReadItemDto>> GetItemsByTouristAsync(Guid touristId);
}

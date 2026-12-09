using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Application.ShoppingCarts;
using Payment.Domain.Discounts;
using Shared.Jobs.Contracts;

namespace Payment.Application.Shopping;

// Runs when a discount starts, so the carts show its discounted price. The price is computed from
// the current state, so a late or repeated run gives the same result.
public sealed class DiscountStartJobHandler : IJobHandler
{
    public const string JobKind = "payment.discount-start";

    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly IShoppingCartRepository _shoppingCartRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DiscountStartJobHandler(
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        IShoppingCartRepository shoppingCartRepository,
        IUnitOfWork unitOfWork)
    {
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _shoppingCartRepository = shoppingCartRepository;
        _unitOfWork = unitOfWork;
    }

    public string Kind => JobKind;

    public async Task ExecuteAsync(Guid subjectId)
    {
        var discount = await _discountRepository.GetByIdAsync(subjectId);
        if (discount is null)
        {
            return;
        }

        var products = await _productRepository.GetByEntitiesAsync(discount.ProductIds);
        var carts = await _shoppingCartRepository.GetContainingProductsAsync(discount.ProductIds);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        foreach (var product in products)
        {
            var price = Discount.GetCurrentPrice(
                product.Price,
                discount.Percentage,
                discount.Period.StartDate,
                discount.Period.EndDate,
                discount.EndedEarlyAt,
                today);
            foreach (var cart in carts.Where(cart => cart.Items.Any(item => item.EntityId == product.EntityId)))
            {
                cart.ChangeItemPrice(product.EntityId, price);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }
}

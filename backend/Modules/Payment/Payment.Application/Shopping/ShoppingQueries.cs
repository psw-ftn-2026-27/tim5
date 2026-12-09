using Exploration.Contracts;
using Games.Contracts;
using Payment.Application.Coupons;
using Payment.Application.GiftCards;
using Payment.Application.Products;
using Payment.Application.Purchases;
using Payment.Application.ShoppingCarts;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Payment.Domain.ShoppingCarts;
using Shared.Domain.Exceptions;

namespace Payment.Application.Shopping;

public sealed class ShoppingQueries
{
    private readonly IProductReadRepository _productReadRepository;
    private readonly IShoppingCartReadRepository _shoppingCartReadRepository;
    private readonly ICouponRepository _couponRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPurchaseReadRepository _purchaseReadRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;
    private readonly BenefitCalculator _benefitCalculator;

    public ShoppingQueries(
        IProductReadRepository productReadRepository,
        IShoppingCartReadRepository shoppingCartReadRepository,
        ICouponRepository couponRepository,
        IGiftCardRepository giftCardRepository,
        IPurchaseReadRepository purchaseReadRepository,
        IExplorationApi explorationApi,
        IGamesApi gamesApi,
        BenefitCalculator benefitCalculator)
    {
        _productReadRepository = productReadRepository;
        _shoppingCartReadRepository = shoppingCartReadRepository;
        _couponRepository = couponRepository;
        _giftCardRepository = giftCardRepository;
        _purchaseReadRepository = purchaseReadRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
        _benefitCalculator = benefitCalculator;
    }

    public async Task<ProductDto> GetProductAsync(Guid entityId)
    {
        var unavailableTourIds = await _explorationApi.GetUnavailableToursAsync([entityId]);
        var unavailableHuntIds = await _gamesApi.GetUnavailableHuntsAsync([entityId]);
        if (unavailableTourIds.Contains(entityId) || unavailableHuntIds.Contains(entityId))
        {
            throw new NotFoundException($"Product {entityId} does not exist.");
        }

        var items = await _productReadRepository.GetPriceDetailsAsync([entityId]);
        var item = items.SingleOrDefault()
            ?? throw new NotFoundException($"Product {entityId} does not exist.");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var activeDiscount = FindActiveDiscount(item, today);
        if (activeDiscount is null)
        {
            return new ProductDto(item.Name, item.FullPrice, null, null);
        }

        return new ProductDto(item.Name, item.FullPrice, GetCurrentPrice(item, activeDiscount, today), activeDiscount.Percentage);
    }

    public async Task<ShoppingCartDto> GetMyCartAsync(Guid touristId)
    {
        var cartItems = await _shoppingCartReadRepository.GetItemsByTouristAsync(touristId);
        var products = await GetPriceDetailsAsync(cartItems);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var items = cartItems.Select(cartItem =>
        {
            var product = GetProduct(products, cartItem.EntityId);
            var activeDiscount = FindActiveDiscount(product, today);
            return activeDiscount is null
                ? new OrderItemDto(cartItem.EntityId, cartItem.Name, product.FullPrice, null, null)
                : new OrderItemDto(
                    cartItem.EntityId,
                    cartItem.Name,
                    product.FullPrice,
                    GetCurrentPrice(product, activeDiscount, today),
                    activeDiscount.Percentage);
        }).ToList();

        return new ShoppingCartDto(items, items.Sum(item => item.DiscountedPrice ?? item.Price));
    }

    public async Task<CheckoutPreviewDto> GetCheckoutPreviewAsync(Guid touristId, string? couponCode, Guid? giftCardId)
    {
        var items = await GetCheckoutItemsAsync(touristId);
        var normalizedCode = ShoppingService.NormalizeCouponCode(couponCode);
        var coupon = normalizedCode is null ? null : await _couponRepository.GetByCodeAsync(normalizedCode);
        var giftCard = giftCardId is Guid id ? await _giftCardRepository.GetByIdAsync(id) : null;
        var calculation = _benefitCalculator.Calculate(items, coupon, normalizedCode, giftCard, touristId, DateTime.UtcNow);

        return new CheckoutPreviewDto(
            calculation.CartTotal,
            calculation.CouponId,
            coupon?.Code,
            calculation.CouponDiscount,
            calculation.GiftCardId,
            calculation.GiftCardDiscount,
            calculation.Total,
            calculation.CouponMessage,
            calculation.GiftCardMessage);
    }

    public async Task<PurchaseDto> GetPurchaseAsync(Guid id, Guid touristId)
    {
        return await _purchaseReadRepository.GetByIdForTouristAsync(id, touristId)
            ?? throw new NotFoundException($"Purchase {id} does not exist.");
    }

    private async Task<List<CheckoutItem>> GetCheckoutItemsAsync(Guid touristId)
    {
        var cartItems = await _shoppingCartReadRepository.GetItemsByTouristAsync(touristId);
        var products = await GetPriceDetailsAsync(cartItems);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return cartItems.Select(cartItem =>
        {
            var product = GetProduct(products, cartItem.EntityId);
            var price = GetCurrentPrice(product, FindActiveDiscount(product, today), today);
            return new CheckoutItem(cartItem.EntityId, cartItem.Name, price, product.OwnerId);
        }).ToList();
    }

    private async Task<Dictionary<Guid, ProductPriceReadItemDto>> GetPriceDetailsAsync(IReadOnlyList<CartItemReadItemDto> cartItems)
    {
        var entityIds = cartItems.Select(item => item.EntityId).ToList();
        var products = await _productReadRepository.GetPriceDetailsAsync(entityIds);
        return products.ToDictionary(product => product.EntityId);
    }

    private static ProductPriceReadItemDto GetProduct(Dictionary<Guid, ProductPriceReadItemDto> products, Guid entityId)
    {
        return products.GetValueOrDefault(entityId)
            ?? throw new NotFoundException($"Product {entityId} does not exist.");
    }

    private static DiscountTermsReadItemDto? FindActiveDiscount(ProductPriceReadItemDto product, DateOnly today)
    {
        return product.Discounts.FirstOrDefault(discount =>
            Discount.GetState(discount.StartDate, discount.EndDate, discount.EndedEarlyAt, today) == DiscountState.Active);
    }

    private static int GetCurrentPrice(ProductPriceReadItemDto product, DiscountTermsReadItemDto? activeDiscount, DateOnly today)
    {
        if (activeDiscount is null)
        {
            return product.FullPrice;
        }

        return Discount.GetCurrentPrice(
            new Price(product.FullPrice),
            new DiscountPercentage(activeDiscount.Percentage),
            activeDiscount.StartDate,
            activeDiscount.EndDate,
            activeDiscount.EndedEarlyAt,
            today).Value;
    }
}

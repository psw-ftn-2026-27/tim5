using Payment.Application.Bundles;
using Payment.Application.Coupons;
using Payment.Application.GiftCards;
using Payment.Application.Products;
using Payment.Application.PurchaseTokens;
using Payment.Application.Purchases;
using Payment.Application.ShoppingCarts;
using Payment.Domain.Bundles;
using Payment.Domain.ShoppingCarts;
using Shared.Domain.Exceptions;

namespace Payment.Application.Shopping;

public sealed class ShoppingQueries
{
    private readonly IProductReadRepository _productReadRepository;
    private readonly IShoppingCartReadRepository _shoppingCartReadRepository;
    private readonly IShoppingCartRepository _shoppingCartRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICouponRepository _couponRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPurchaseReadRepository _purchaseReadRepository;
    private readonly IBundleRepository _bundleRepository;
    private readonly IPurchaseTokenRepository _purchaseTokenRepository;
    private readonly BenefitCalculator _benefitCalculator;

    public ShoppingQueries(
        IProductReadRepository productReadRepository,
        IShoppingCartReadRepository shoppingCartReadRepository,
        IShoppingCartRepository shoppingCartRepository,
        IProductRepository productRepository,
        ICouponRepository couponRepository,
        IGiftCardRepository giftCardRepository,
        IPurchaseReadRepository purchaseReadRepository,
        IBundleRepository bundleRepository,
        IPurchaseTokenRepository purchaseTokenRepository,
        BenefitCalculator benefitCalculator)
    {
        _productReadRepository = productReadRepository;
        _shoppingCartReadRepository = shoppingCartReadRepository;
        _shoppingCartRepository = shoppingCartRepository;
        _productRepository = productRepository;
        _couponRepository = couponRepository;
        _giftCardRepository = giftCardRepository;
        _purchaseReadRepository = purchaseReadRepository;
        _bundleRepository = bundleRepository;
        _purchaseTokenRepository = purchaseTokenRepository;
        _benefitCalculator = benefitCalculator;
    }

    public async Task<ProductDto> GetProductAsync(Guid entityId)
    {
        return await _productReadRepository.GetByEntityAsync(entityId)
            ?? throw new NotFoundException($"Product {entityId} does not exist.");
    }

    public async Task<ShoppingCartDto> GetMyCartAsync(Guid touristId)
    {
        var cart = await _shoppingCartReadRepository.GetByTouristAsync(touristId);
        if (cart is null)
        {
            return new ShoppingCartDto([], 0);
        }

        var bundles = await _bundleRepository.GetByIdsAsync(cart.Items.Select(item => item.EntityId).ToList());
        var ownedProductIds = await GetOwnedProductIdsAsync(touristId, bundles);
        var items = new List<OrderItemDto>();
        foreach (var item in cart.Items)
        {
            var bundle = bundles.FirstOrDefault(bundle => bundle.Id == item.EntityId);
            if (bundle is null)
            {
                items.Add(item);
                continue;
            }

            var price = bundle.PriceFor(await GetBundleProductsAsync(bundle), ownedProductIds);
            items.Add(item with { Price = price.FinalPrice, BasePrice = price.BasePrice, OwnedDeduction = price.OwnedDeduction });
        }

        return new ShoppingCartDto(items, items.Sum(item => item.Price));
    }

    public async Task<CheckoutPreviewDto> GetCheckoutPreviewAsync(Guid touristId, string? couponCode, Guid? giftCardId)
    {
        var cart = await _shoppingCartRepository.GetByTouristAsync(touristId);
        var items = cart is null ? [] : await GetCheckoutItemsAsync(touristId, cart);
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

    private async Task<List<CheckoutItem>> GetCheckoutItemsAsync(Guid touristId, ShoppingCart cart)
    {
        var bundles = await _bundleRepository.GetByIdsAsync(cart.Items.Select(item => item.EntityId).ToList());
        var ownedProductIds = await GetOwnedProductIdsAsync(touristId, bundles);
        var items = new List<CheckoutItem>();
        foreach (var item in cart.Items)
        {
            var product = await _productRepository.GetByEntityAsync(item.EntityId)
                ?? throw new NotFoundException($"Product {item.EntityId} does not exist.");
            var bundle = bundles.FirstOrDefault(bundle => bundle.Id == item.EntityId);
            var price = bundle is null
                ? item.Price.Value
                : bundle.PriceFor(await GetBundleProductsAsync(bundle), ownedProductIds).FinalPrice;
            items.Add(new CheckoutItem(item.EntityId, item.Name, price, product.OwnerId));
        }

        return items;
    }

    // The products of a bundle with their current prices; a bundle never contains another bundle.
    private async Task<List<BundleProduct>> GetBundleProductsAsync(Bundle bundle)
    {
        var products = await _productRepository.GetByEntitiesAsync(bundle.ProductIds);
        return products
            .Select(product => new BundleProduct(product.EntityId, product.OwnerId, product.Price, product.IsArchived, false))
            .ToList();
    }

    private async Task<List<Guid>> GetOwnedProductIdsAsync(Guid touristId, IReadOnlyList<Bundle> bundles)
    {
        var productIds = bundles.SelectMany(bundle => bundle.ProductIds).Distinct().ToList();
        var tokens = await _purchaseTokenRepository.GetByTouristAndEntitiesAsync(touristId, productIds);
        return tokens.Select(token => token.EntityId).ToList();
    }
}

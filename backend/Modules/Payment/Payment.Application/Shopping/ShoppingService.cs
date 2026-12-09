using Payment.Application.Bundles;
using Payment.Application.Coupons;
using Payment.Application.GiftCards;
using Payment.Application.Products;
using Payment.Application.PurchasedBundles;
using Payment.Application.Purchases;
using Payment.Application.ShoppingCarts;
using Payment.Application.PurchaseTokens;
using Payment.Application.Wallets;
using Payment.Domain.Bundles;
using Payment.Domain.PurchasedBundles;
using Payment.Domain.Purchases;
using Payment.Domain.ShoppingCarts;
using Payment.Domain.PurchaseTokens;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.Shopping;

public sealed class ShoppingService
{
    private readonly IShoppingCartRepository _shoppingCartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IPurchaseTokenRepository _purchaseTokenRepository;
    private readonly ICouponRepository _couponRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IBundleRepository _bundleRepository;
    private readonly IPurchasedBundleRepository _purchasedBundleRepository;
    private readonly BenefitCalculator _benefitCalculator;
    private readonly IUnitOfWork _unitOfWork;

    public ShoppingService(
        IShoppingCartRepository shoppingCartRepository,
        IProductRepository productRepository,
        IWalletRepository walletRepository,
        IPurchaseTokenRepository purchaseTokenRepository,
        ICouponRepository couponRepository,
        IGiftCardRepository giftCardRepository,
        IPurchaseRepository purchaseRepository,
        IBundleRepository bundleRepository,
        IPurchasedBundleRepository purchasedBundleRepository,
        BenefitCalculator benefitCalculator,
        IUnitOfWork unitOfWork)
    {
        _shoppingCartRepository = shoppingCartRepository;
        _productRepository = productRepository;
        _walletRepository = walletRepository;
        _purchaseTokenRepository = purchaseTokenRepository;
        _couponRepository = couponRepository;
        _giftCardRepository = giftCardRepository;
        _purchaseRepository = purchaseRepository;
        _bundleRepository = bundleRepository;
        _purchasedBundleRepository = purchasedBundleRepository;
        _benefitCalculator = benefitCalculator;
        _unitOfWork = unitOfWork;
    }

    public async Task AddToCartAsync(Guid touristId, AddToCartDto dto)
    {
        var product = await _productRepository.GetByEntityAsync(dto.EntityId)
            ?? throw new NotFoundException($"Product {dto.EntityId} does not exist.");

        var token = await _purchaseTokenRepository.GetByTouristAndEntityAsync(touristId, product.EntityId);

        var bundle = await _bundleRepository.GetByIdAsync(product.EntityId);
        if (bundle is not null)
        {
            var ownedProductIds = await GetOwnedProductIdsAsync(touristId, [bundle]);
            bundle.EnsureCanBeBought(await GetBundleProductsAsync(bundle), ownedProductIds);
        }

        var cart = await _shoppingCartRepository.GetByTouristAsync(touristId);
        if (cart is null)
        {
            cart = new ShoppingCart(touristId);
            _shoppingCartRepository.Add(cart);
        }

        cart.AddItem(
            product.EntityId,
            product.Name,
            product.Price,
            product.OwnerId,
            token is not null,
            product.IsArchived,
            bundle is null ? [] : bundle.ProductIds);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveFromCartAsync(Guid touristId, Guid entityId)
    {
        var cart = await _shoppingCartRepository.GetByTouristAsync(touristId)
            ?? throw new NotFoundException($"Tourist {touristId} has no cart.");

        cart.RemoveItem(entityId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Guid> CheckoutAsync(Guid touristId, CheckoutBenefitsDto? benefits)
    {
        var cart = await _shoppingCartRepository.GetByTouristAsync(touristId)
            ?? throw new Shared.Domain.Exceptions.DomainException("An empty cart cannot be paid.");
        var now = DateTime.UtcNow;
        var bundles = await _bundleRepository.GetByIdsAsync(cart.Items.Select(item => item.EntityId).ToList());
        var ownedProductIds = await GetOwnedProductIdsAsync(touristId, bundles);
        var items = await GetCheckoutItemsAsync(cart, bundles, ownedProductIds);
        var couponCode = NormalizeCouponCode(benefits?.CouponCode);
        var coupon = couponCode is null ? null : await _couponRepository.GetByCodeAsync(couponCode);
        var giftCard = benefits?.GiftCardId is Guid giftCardId
            ? await _giftCardRepository.GetByIdAsync(giftCardId)
            : null;

        var entityIds = cart.Items.Select(item => item.EntityId).ToList();
        var products = await _productRepository.GetByEntitiesAsync(entityIds);
        var availableEntityIds = products
            .Where(product => !product.IsArchived)
            .Select(product => product.EntityId)
            .ToList();

        if (benefits?.GiftCardId is not null && giftCard is null)
        {
            throw new Shared.Domain.Exceptions.DomainException("The selected gift card does not exist.");
        }

        var calculation = _benefitCalculator.Calculate(items, coupon, couponCode, giftCard, touristId, now);
        if (calculation.CouponMessage is not null)
        {
            throw new Shared.Domain.Exceptions.DomainException(calculation.CouponMessage);
        }

        if (calculation.GiftCardMessage is not null)
        {
            throw new Shared.Domain.Exceptions.DomainException(calculation.GiftCardMessage);
        }

        // Validate availability and empty-cart rules before changing any tracked purchase state.
        var checkedOutItems = cart.Checkout(availableEntityIds);

        if (calculation.WalletItems.Count > 0)
        {
            var existingWallet = await _walletRepository.GetByTouristAsync(touristId);
            var wallet = existingWallet ?? new Wallet(touristId);
            wallet.Purchase(calculation.WalletItems, now);
            if (existingWallet is null)
            {
                _walletRepository.Add(wallet);
            }
        }

        if (calculation.GiftCardId is not null)
        {
            giftCard!.Redeem(touristId, now);
        }

        var purchase = new Purchase(
            touristId,
            calculation.Total,
            calculation.CouponId,
            calculation.CouponDiscount,
            calculation.GiftCardId,
            calculation.GiftCardDiscount,
            now);
        _purchaseRepository.Add(purchase);

        foreach (var item in checkedOutItems)
        {
            var bundle = bundles.FirstOrDefault(bundle => bundle.Id == item.EntityId);
            if (bundle is null)
            {
                _purchaseTokenRepository.Add(new PurchaseToken(touristId, item.EntityId, now));
                continue;
            }

            foreach (var productId in bundle.ProductsToUnlock(ownedProductIds))
            {
                _purchaseTokenRepository.Add(new PurchaseToken(touristId, productId, now));
            }

            // A line the benefits brought down to 0 EC has no wallet item, so the bundle was paid 0 EC.
            var paidPrice = calculation.WalletItems.FirstOrDefault(walletItem => walletItem.EntityId == bundle.Id)?.Price.Value ?? 0;
            _purchasedBundleRepository.Add(new PurchasedBundle(touristId, bundle.Id, paidPrice, now));
        }

        await _unitOfWork.SaveChangesAsync();
        return purchase.Id;
    }

    private async Task<List<CheckoutItem>> GetCheckoutItemsAsync(
        ShoppingCart cart,
        IReadOnlyList<Bundle> bundles,
        IReadOnlyCollection<Guid> ownedProductIds)
    {
        var items = new List<CheckoutItem>();
        foreach (var item in cart.Items)
        {
            var product = await _productRepository.GetByEntityAsync(item.EntityId)
                ?? throw new NotFoundException($"Product {item.EntityId} does not exist.");
            var price = item.Price.Value;
            var bundle = bundles.FirstOrDefault(bundle => bundle.Id == item.EntityId);
            if (bundle is not null)
            {
                var bundleProducts = await GetBundleProductsAsync(bundle);
                bundle.EnsureCanBeBought(bundleProducts, ownedProductIds);
                price = bundle.PriceFor(bundleProducts, ownedProductIds).FinalPrice;
            }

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

    internal static string? NormalizeCouponCode(string? couponCode)
    {
        return string.IsNullOrWhiteSpace(couponCode) ? null : couponCode.Trim();
    }
}
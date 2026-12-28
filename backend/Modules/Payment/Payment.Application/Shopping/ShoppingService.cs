using Payment.Application.Bundles;
using Exploration.Contracts;
using Games.Contracts;
using Payment.Application.Coupons;
using Payment.Application.Discounts;
using Payment.Application.EarningEntries;
using Payment.Application.GiftCards;
using Payment.Application.Products;
using Payment.Application.PlatformCommissions;
using Payment.Application.PurchasedBundles;
using Payment.Application.Purchases;
using Payment.Application.ShoppingCarts;
using Payment.Application.PurchaseTokens;
using Payment.Application.Wallets;
using Payment.Domain.Bundles;
using Payment.Domain.PurchasedBundles;
using Payment.Domain.Discounts;
using Payment.Domain.EarningEntries;
using Payment.Domain.PlatformCommissions;
using Payment.Domain.Products;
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
    private readonly IDiscountRepository _discountRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IPurchaseTokenRepository _purchaseTokenRepository;
    private readonly ICouponRepository _couponRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IBundleRepository _bundleRepository;
    private readonly IPurchasedBundleRepository _purchasedBundleRepository;
    private readonly IPlatformCommissionRepository _platformCommissionRepository;
    private readonly IEarningEntryRepository _earningEntryRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;
    private readonly BenefitCalculator _benefitCalculator;
    private readonly EarningsSplitter _earningsSplitter;
    private readonly IUnitOfWork _unitOfWork;

    public ShoppingService(
        IShoppingCartRepository shoppingCartRepository,
        IProductRepository productRepository,
        IDiscountRepository discountRepository,
        IWalletRepository walletRepository,
        IPurchaseTokenRepository purchaseTokenRepository,
        ICouponRepository couponRepository,
        IGiftCardRepository giftCardRepository,
        IPurchaseRepository purchaseRepository,
        IBundleRepository bundleRepository,
        IPurchasedBundleRepository purchasedBundleRepository,
        IPlatformCommissionRepository platformCommissionRepository,
        IEarningEntryRepository earningEntryRepository,
        IExplorationApi explorationApi,
        IGamesApi gamesApi,
        BenefitCalculator benefitCalculator,
        EarningsSplitter earningsSplitter,
        IUnitOfWork unitOfWork)
    {
        _shoppingCartRepository = shoppingCartRepository;
        _productRepository = productRepository;
        _discountRepository = discountRepository;
        _walletRepository = walletRepository;
        _purchaseTokenRepository = purchaseTokenRepository;
        _couponRepository = couponRepository;
        _giftCardRepository = giftCardRepository;
        _purchaseRepository = purchaseRepository;
        _bundleRepository = bundleRepository;
        _purchasedBundleRepository = purchasedBundleRepository;
        _platformCommissionRepository = platformCommissionRepository;
        _earningEntryRepository = earningEntryRepository;
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
        _benefitCalculator = benefitCalculator;
        _earningsSplitter = earningsSplitter;
        _unitOfWork = unitOfWork;
    }

    public async Task AddToCartAsync(Guid touristId, AddToCartDto dto)
    {
        var product = await _productRepository.GetByEntityAsync(dto.EntityId)
            ?? throw new NotFoundException($"Product {dto.EntityId} does not exist.");

        var discounts = await _discountRepository.GetByProductsAsync([product.EntityId]);
        var currentPrice = GetCurrentPrice(product, discounts, DateOnly.FromDateTime(DateTime.UtcNow));

        var token = await _purchaseTokenRepository.GetByTouristAndEntityAsync(touristId, product.EntityId);
        var bundle = await _bundleRepository.GetByIdAsync(product.EntityId);
        var unavailableEntityIds = await GetUnavailableEntityIdsAsync(
            bundle is null ? [product.EntityId] : [product.EntityId, .. bundle.ProductIds]);
        if (bundle is not null)
        {
            var ownedProductIds = await GetOwnedProductIdsAsync(touristId, [bundle]);
            bundle.EnsureCanBeBought(await GetBundleProductsAsync(bundle, unavailableEntityIds), ownedProductIds);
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
            currentPrice,
            product.OwnerId,
            token is not null,
            unavailableEntityIds.Contains(product.EntityId),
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

    public async Task<Guid> CheckoutAsync(Guid touristId, CheckoutBenefitsDto checkout)
    {
        var cart = await _shoppingCartRepository.GetByTouristAsync(touristId)
            ?? throw new Shared.Domain.Exceptions.DomainException("An empty cart cannot be paid.");
        var now = DateTime.UtcNow;
        var entityIds = cart.Items.Select(item => item.EntityId).ToList();
        var products = await GetProductsAsync(entityIds);
        var discounts = await _discountRepository.GetByProductsAsync(entityIds);
        var currentPrices = products.Values.ToDictionary(
            product => product.EntityId,
            product => GetCurrentPrice(product, discounts, DateOnly.FromDateTime(now)));

        // A bundle is priced for this buyer instead: what they already own is deducted.
        var bundles = await _bundleRepository.GetByIdsAsync(entityIds);
        var ownedProductIds = await GetOwnedProductIdsAsync(touristId, bundles);
        var unavailableEntityIds = await GetUnavailableEntityIdsAsync(
            entityIds.Concat(bundles.SelectMany(bundle => bundle.ProductIds)).Distinct().ToList());
        var unlockedBundleProducts = new Dictionary<Guid, IReadOnlyList<BundleProduct>>();
        foreach (var bundle in bundles)
        {
            var bundleProducts = await GetBundleProductsAsync(bundle, unavailableEntityIds);
            bundle.EnsureCanBeBought(bundleProducts, ownedProductIds);
            currentPrices[bundle.Id] = new Price(bundle.PriceFor(bundleProducts, ownedProductIds).FinalPrice);
            var productsToUnlock = bundle.ProductsToUnlock(ownedProductIds);
            unlockedBundleProducts[bundle.Id] = bundleProducts
                .Where(product => productsToUnlock.Contains(product.ProductId))
                .ToList();
        }

        var couponCode = NormalizeCouponCode(checkout.CouponCode);
        var coupon = couponCode is null ? null : await _couponRepository.GetByCodeAsync(couponCode);
        var giftCard = checkout.GiftCardId is Guid giftCardId
            ? await _giftCardRepository.GetByIdAsync(giftCardId)
            : null;

        if (checkout.GiftCardId is not null && giftCard is null)
        {
            throw new Shared.Domain.Exceptions.DomainException("The selected gift card does not exist.");
        }

        // Validate the empty-cart, availability and price rules before changing any tracked purchase state.
        var checkedOutItems = cart.Checkout(unavailableEntityIds, currentPrices, checkout.ShownTotal);

        var items = checkedOutItems
            .Select(item => new CheckoutItem(item.EntityId, item.Name, item.Price.Value, products[item.EntityId].OwnerId))
            .ToList();
        var calculation = _benefitCalculator.Calculate(items, coupon, couponCode, giftCard, touristId, now);
        if (calculation.CouponMessage is not null)
        {
            throw new Shared.Domain.Exceptions.DomainException(calculation.CouponMessage);
        }

        if (calculation.GiftCardMessage is not null)
        {
            throw new Shared.Domain.Exceptions.DomainException(calculation.GiftCardMessage);
        }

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

        var commission = await _platformCommissionRepository.GetAsync() ?? PlatformCommission.CreateDefault();
        var soldItems = checkedOutItems
            .Select(item => new SoldItem(
                item.EntityId,
                products[item.EntityId].OwnerId,
                products[item.EntityId].Price.Value,
                item.Price.Value,
                FindActiveDiscount(products[item.EntityId], discounts, DateOnly.FromDateTime(now))?.Id))
            .ToList();
        var earningEntries = _earningsSplitter.Split(
            purchase.Id, soldItems, calculation, unlockedBundleProducts, commission, now);
        foreach (var entry in earningEntries)
        {
            _earningEntryRepository.Add(entry);
        }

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

    private async Task<IReadOnlyCollection<Guid>> GetUnavailableEntityIdsAsync(IReadOnlyCollection<Guid> entityIds)
    {
        var unavailableTourIds = await _explorationApi.GetUnavailableToursAsync(entityIds);
        var unavailableHuntIds = await _gamesApi.GetUnavailableHuntsAsync(entityIds);
        return unavailableTourIds.Union(unavailableHuntIds).ToList();
    }

    private async Task<Dictionary<Guid, Product>> GetProductsAsync(IReadOnlyList<Guid> entityIds)
    {
        var products = (await _productRepository.GetByEntitiesAsync(entityIds))
            .ToDictionary(product => product.EntityId);
        foreach (var entityId in entityIds)
        {
            if (!products.ContainsKey(entityId))
            {
                throw new NotFoundException($"Product {entityId} does not exist.");
            }
        }

        return products;
    }

    private static Price GetCurrentPrice(Product product, IEnumerable<Discount> discounts, DateOnly today)
    {
        var activeDiscount = FindActiveDiscount(product, discounts, today);
        if (activeDiscount is null)
        {
            return product.Price;
        }

        return Discount.GetCurrentPrice(
            product.Price,
            activeDiscount.Percentage,
            activeDiscount.Period.StartDate,
            activeDiscount.Period.EndDate,
            activeDiscount.EndedEarlyAt,
            today);
    }

    private static Discount? FindActiveDiscount(Product product, IEnumerable<Discount> discounts, DateOnly today)
    {
        return discounts.FirstOrDefault(discount =>
            discount.ProductIds.Contains(product.EntityId) && discount.GetState(today) == DiscountState.Active);
    }

    // The products of a bundle with their current prices and availability; a bundle never contains another bundle.
    private async Task<List<BundleProduct>> GetBundleProductsAsync(Bundle bundle, IReadOnlyCollection<Guid> unavailableEntityIds)
    {
        var products = await _productRepository.GetByEntitiesAsync(bundle.ProductIds);
        return products
            .Select(product => new BundleProduct(
                product.EntityId, product.Name, product.OwnerId, product.Price, unavailableEntityIds.Contains(product.EntityId), false))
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
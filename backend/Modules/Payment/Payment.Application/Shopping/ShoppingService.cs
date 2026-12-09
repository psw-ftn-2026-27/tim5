using Exploration.Contracts;
using Games.Contracts;
using Payment.Application.Coupons;
using Payment.Application.Discounts;
using Payment.Application.GiftCards;
using Payment.Application.Products;
using Payment.Application.Purchases;
using Payment.Application.ShoppingCarts;
using Payment.Application.PurchaseTokens;
using Payment.Application.Wallets;
using Payment.Domain.Discounts;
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
    private readonly IExplorationApi _explorationApi;
    private readonly IGamesApi _gamesApi;
    private readonly BenefitCalculator _benefitCalculator;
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
        IExplorationApi explorationApi,
        IGamesApi gamesApi,
        BenefitCalculator benefitCalculator,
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
        _explorationApi = explorationApi;
        _gamesApi = gamesApi;
        _benefitCalculator = benefitCalculator;
        _unitOfWork = unitOfWork;
    }

    public async Task AddToCartAsync(Guid touristId, AddToCartDto dto)
    {
        var product = await _productRepository.GetByEntityAsync(dto.EntityId)
            ?? throw new NotFoundException($"Product {dto.EntityId} does not exist.");

        var discounts = await _discountRepository.GetByProductsAsync([product.EntityId]);
        var currentPrice = GetCurrentPrice(product, discounts, DateOnly.FromDateTime(DateTime.UtcNow));

        var token = await _purchaseTokenRepository.GetByTouristAndEntityAsync(touristId, product.EntityId);
        var unavailableEntityIds = await GetUnavailableEntityIdsAsync([product.EntityId]);

        var cart = await _shoppingCartRepository.GetByTouristAsync(touristId);
        if (cart is null)
        {
            cart = new ShoppingCart(touristId);
            _shoppingCartRepository.Add(cart);
        }

        cart.AddItem(product.EntityId, product.Name, currentPrice, product.OwnerId, token is not null, unavailableEntityIds.Contains(product.EntityId));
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
        var couponCode = NormalizeCouponCode(checkout.CouponCode);
        var coupon = couponCode is null ? null : await _couponRepository.GetByCodeAsync(couponCode);
        var giftCard = checkout.GiftCardId is Guid giftCardId
            ? await _giftCardRepository.GetByIdAsync(giftCardId)
            : null;

        var unavailableEntityIds = await GetUnavailableEntityIdsAsync(entityIds);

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

        foreach (var item in checkedOutItems)
        {
            _purchaseTokenRepository.Add(new PurchaseToken(touristId, item.EntityId, now));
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
        var activeDiscount = discounts.FirstOrDefault(discount =>
            discount.ProductIds.Contains(product.EntityId) && discount.GetState(today) == DiscountState.Active);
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

    internal static string? NormalizeCouponCode(string? couponCode)
    {
        return string.IsNullOrWhiteSpace(couponCode) ? null : couponCode.Trim();
    }
}
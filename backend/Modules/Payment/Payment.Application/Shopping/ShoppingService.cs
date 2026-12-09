using Exploration.Contracts;
using Payment.Application.Coupons;
using Payment.Application.Discounts;
using Payment.Application.GiftCards;
using Payment.Application.Products;
using Payment.Application.Purchases;
using Payment.Application.ShoppingCarts;
using Payment.Application.TourPurchaseTokens;
using Payment.Application.Wallets;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Payment.Domain.Purchases;
using Payment.Domain.ShoppingCarts;
using Payment.Domain.TourPurchaseTokens;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.Shopping;

public sealed class ShoppingService
{
    private readonly IShoppingCartRepository _shoppingCartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly ITourPurchaseTokenRepository _tourPurchaseTokenRepository;
    private readonly IExplorationApi _explorationApi;
    private readonly ICouponRepository _couponRepository;
    private readonly IGiftCardRepository _giftCardRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly BenefitCalculator _benefitCalculator;
    private readonly IUnitOfWork _unitOfWork;

    public ShoppingService(
        IShoppingCartRepository shoppingCartRepository,
        IProductRepository productRepository,
        IDiscountRepository discountRepository,
        IWalletRepository walletRepository,
        ITourPurchaseTokenRepository tourPurchaseTokenRepository,
        IExplorationApi explorationApi,
        ICouponRepository couponRepository,
        IGiftCardRepository giftCardRepository,
        IPurchaseRepository purchaseRepository,
        BenefitCalculator benefitCalculator,
        IUnitOfWork unitOfWork)
    {
        _shoppingCartRepository = shoppingCartRepository;
        _productRepository = productRepository;
        _discountRepository = discountRepository;
        _walletRepository = walletRepository;
        _tourPurchaseTokenRepository = tourPurchaseTokenRepository;
        _explorationApi = explorationApi;
        _couponRepository = couponRepository;
        _giftCardRepository = giftCardRepository;
        _purchaseRepository = purchaseRepository;
        _benefitCalculator = benefitCalculator;
        _unitOfWork = unitOfWork;
    }

    public async Task AddToCartAsync(Guid touristId, AddToCartDto dto)
    {
        var product = await _productRepository.GetByEntityAsync(dto.EntityId)
            ?? throw new NotFoundException($"Tour {dto.EntityId} has no product.");

        var discounts = await _discountRepository.GetByProductsAsync([product.EntityId]);
        var currentPrice = GetCurrentPrice(product, discounts, DateOnly.FromDateTime(DateTime.UtcNow));

        var token = await _tourPurchaseTokenRepository.GetByTouristAndEntityAsync(touristId, product.EntityId);

        var cart = await _shoppingCartRepository.GetByTouristAsync(touristId);
        if (cart is null)
        {
            cart = new ShoppingCart(touristId);
            _shoppingCartRepository.Add(cart);
        }

        cart.AddItem(product.EntityId, product.Name, currentPrice, product.OwnerId, token is not null);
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
        var tourIds = cart.Items.Select(item => item.EntityId).ToList();
        var products = await GetProductsAsync(tourIds);
        var discounts = await _discountRepository.GetByProductsAsync(tourIds);
        var currentPrices = products.Values.ToDictionary(
            product => product.EntityId,
            product => GetCurrentPrice(product, discounts, DateOnly.FromDateTime(now)));
        var couponCode = NormalizeCouponCode(checkout.CouponCode);
        var coupon = couponCode is null ? null : await _couponRepository.GetByCodeAsync(couponCode);
        var giftCard = checkout.GiftCardId is Guid giftCardId
            ? await _giftCardRepository.GetByIdAsync(giftCardId)
            : null;

        var publishedTourIds = await _explorationApi.GetPublishedAsync(tourIds);

        if (checkout.GiftCardId is not null && giftCard is null)
        {
            throw new Shared.Domain.Exceptions.DomainException("The selected gift card does not exist.");
        }

        // Validate the empty-cart, availability and price rules before changing any tracked purchase state.
        var checkedOutItems = cart.Checkout(publishedTourIds, currentPrices, checkout.ShownTotal);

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
            _tourPurchaseTokenRepository.Add(new TourPurchaseToken(touristId, item.EntityId, now));
        }

        await _unitOfWork.SaveChangesAsync();
        return purchase.Id;
    }

    private async Task<Dictionary<Guid, Product>> GetProductsAsync(IReadOnlyList<Guid> tourIds)
    {
        var products = (await _productRepository.GetByEntitiesAsync(tourIds))
            .ToDictionary(product => product.EntityId);
        foreach (var tourId in tourIds)
        {
            if (!products.ContainsKey(tourId))
            {
                throw new NotFoundException($"Tour {tourId} has no product.");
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
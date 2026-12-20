using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Shopping;
using Payment.Domain.Wallets;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Shopping;

public class ShoppingCommandTests : BaseIntegrationTest
{
    private static readonly Guid TouristWithoutCart = Guid.Parse("00000000-0000-0000-0005-000000000099");
    private static readonly Guid TourWithoutProduct = Guid.Parse("00000000-0000-0000-0004-000000000099");

    private static int DiscountedSecondPaidTourPrice =>
        DiscountSeed.ActiveDiscountOfExplorer.Percentage.ApplyTo(ProductSeed.SecondPaidTour.Price).Value;

    private static int CurrentTotalOfPaidTourAndSecondPaidTour => ProductSeed.PaidTour.Price.Value + DiscountedSecondPaidTourPrice;

    public ShoppingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_with_a_cart_adds_a_tour_and_the_cart_holds_it_with_the_product_name_and_price()
    {
        var seeded = ShoppingCartSeed.SecondExplorersCartWithPaidTour;
        var product = ProductSeed.TourListedLongBeforeEndedDiscountWithSales;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(product.EntityId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.ShoppingCarts.Single(cart => cart.Id == seeded.Id);
        stored.Items.Should().HaveCount(seeded.Items.Count + 1);
        stored.Items.Should().ContainSingle(item =>
            item.EntityId == product.EntityId
            && item.Name == product.Name
            && item.Price.Value == product.Price.Value);
    }

    [Fact]
    public async Task A_bundle_added_to_the_cart_keeps_its_products()
    {
        var bundle = BundleSeed.PublishedBundleOfExplorer;
        var client = Factory.CreateClientFor(TouristWithoutCart, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(bundle.Id));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.ShoppingCarts.Single(cart => cart.TouristId == TouristWithoutCart);
        stored.Items.Should().ContainSingle(item => item.EntityId == bundle.Id)
            .Which.BundleProductIds.Should().BeEquivalentTo(bundle.ProductIds);
    }

    [Fact]
    public async Task Tourist_adds_a_tour_on_an_active_discount_and_the_cart_stores_its_discounted_price()
    {
        var product = ProductSeed.SecondPaidTour;
        var client = Factory.CreateClientFor(TouristWithoutCart, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(product.EntityId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.ShoppingCarts.Single(cart => cart.TouristId == TouristWithoutCart);
        stored.Items.Should().ContainSingle(item =>
            item.EntityId == product.EntityId && item.Price.Value == DiscountedSecondPaidTourPrice);
    }

    [Fact]
    public async Task Tourist_without_a_cart_adds_a_tour_and_gets_a_cart_with_that_one_tour()
    {
        var product = ProductSeed.PaidTour;
        var client = Factory.CreateClientFor(TouristWithoutCart, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var cartCountBefore = arrangeContext.ShoppingCarts.Count();

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(product.EntityId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Count().Should().Be(cartCountBefore + 1);
        var stored = assertContext.ShoppingCarts.Single(cart => cart.TouristId == TouristWithoutCart);
        stored.Items.Should().ContainSingle(item => item.EntityId == product.EntityId);
    }

    [Fact]
    public async Task Adding_a_tour_without_a_product_is_rejected_and_leaves_the_carts_unchanged()
    {
        var seeded = ShoppingCartSeed.SecondExplorersCartWithPaidTour;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var cartCountBefore = arrangeContext.ShoppingCarts.Count();

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(TourWithoutProduct));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Count().Should().Be(cartCountBefore);
        var stored = assertContext.ShoppingCarts.Single(cart => cart.Id == seeded.Id);
        stored.Items.Should().HaveSameCount(seeded.Items);
        stored.Items.Should().NotContain(item => item.EntityId == TourWithoutProduct);
    }

    [Fact]
    public async Task Adding_a_tour_that_is_already_in_the_cart_is_rejected_and_leaves_the_cart_unchanged()
    {
        var seeded = ShoppingCartSeed.SecondExplorersCartWithPaidTour;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(ProductSeed.PaidTour.EntityId));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.ShoppingCarts.Single(cart => cart.Id == seeded.Id);
        stored.Items.Should().HaveSameCount(seeded.Items);
    }

    [Fact]
    public async Task Adding_a_bundle_with_a_treasure_hunt_that_is_not_published_in_games_is_rejected_and_leaves_the_cart_unchanged()
    {
        var seeded = ShoppingCartSeed.SecondExplorersCartWithPaidTour;
        var bundle = BundleSeed.PublishedBundleWithDraftHunt;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(bundle.Id));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seeded.Id).Items
            .Select(item => item.EntityId)
            .Should().BeEquivalentTo(seeded.Items.Select(item => item.EntityId));
    }

    [Fact]
    public async Task Tourist_removes_a_tour_and_it_is_no_longer_in_their_cart()
    {
        var seeded = ShoppingCartSeed.SecondExplorersCartWithPaidTour;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var response = await client.DeleteAsync($"/api/payment/cart/items/{ProductSeed.PaidTour.EntityId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.ShoppingCarts.Single(cart => cart.Id == seeded.Id);
        stored.Items.Should().NotContain(item => item.EntityId == ProductSeed.PaidTour.EntityId);
    }

    [Fact]
    public async Task Removing_for_a_tourist_without_a_cart_is_rejected_and_creates_no_cart()
    {
        var client = Factory.CreateClientFor(TouristWithoutCart, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var cartCountBefore = arrangeContext.ShoppingCarts.Count();

        var response = await client.DeleteAsync($"/api/payment/cart/items/{ProductSeed.PaidTour.EntityId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Count().Should().Be(cartCountBefore);
        assertContext.ShoppingCarts.Should().NotContain(cart => cart.TouristId == TouristWithoutCart);
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_a_tour_to_a_cart()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(ProductSeed.PaidTour.EntityId));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_add_a_tour_to_a_cart()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(ProductSeed.PaidTour.EntityId));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_tour_from_a_cart()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/payment/cart/items/{ProductSeed.PaidTour.EntityId}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_remove_a_tour_from_a_cart()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/payment/cart/items/{ProductSeed.PaidTour.EntityId}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Adding_a_tour_the_tourist_has_already_purchased_is_rejected_and_creates_no_cart()
    {
        var token = PurchaseTokenSeed.PaidTourPurchasedByTouristWithoutCart;
        var client = Factory.CreateClientFor(token.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var cartCountBefore = arrangeContext.ShoppingCarts.Count();

        var response = await client.PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(token.EntityId));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Count().Should().Be(cartCountBefore);
        assertContext.ShoppingCarts.Should().NotContain(cart => cart.TouristId == token.TouristId);
    }

    [Fact]
    public async Task Tourist_pays_the_cart_which_empties_it_lowers_the_balance_by_the_total_and_records_a_purchase_and_a_token_for_each_tour()
    {
        var seededCart = ShoppingCartSeed.BuyersCartWithEnoughEC;
        var seededWallet = WalletSeed.BuyersWalletWithEnoughEC;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, CurrentTotalOfPaidTourAndSecondPaidTour));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().BeEmpty();
        var storedWallet = assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id);
        storedWallet.Balance.Should().Be(seededWallet.Balance - CurrentTotalOfPaidTourAndSecondPaidTour);
        storedWallet.Transactions
            .Where(transaction => transaction.Type == TransactionType.Purchase)
            .Select(transaction => new { transaction.EntityId, Amount = transaction.Amount.Value })
            .Should().BeEquivalentTo([
                new { EntityId = (Guid?)ProductSeed.PaidTour.EntityId, Amount = ProductSeed.PaidTour.Price.Value },
                new { EntityId = (Guid?)ProductSeed.SecondPaidTour.EntityId, Amount = DiscountedSecondPaidTourPrice }]);
        assertContext.PurchaseTokens
            .Where(token => token.TouristId == seededCart.TouristId)
            .Select(token => token.EntityId)
            .Should().BeEquivalentTo(seededCart.Items.Select(item => item.EntityId));
    }

    [Fact]
    public async Task Paying_with_too_few_EC_is_rejected_and_leaves_the_cart_the_wallet_and_the_tokens_unchanged()
    {
        var seededCart = ShoppingCartSeed.BuyersCartShortOfEC;
        var seededWallet = WalletSeed.BuyersWalletShortOfEC;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, CurrentTotalOfPaidTourAndSecondPaidTour));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().HaveSameCount(seededCart.Items);
        var storedWallet = assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id);
        storedWallet.Balance.Should().Be(seededWallet.Balance);
        storedWallet.Transactions.Should().HaveSameCount(seededWallet.Transactions);
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
    }

    [Fact]
    public async Task Paying_a_cart_with_a_tour_archived_in_exploration_is_rejected_and_leaves_the_cart_the_wallet_the_tokens_and_the_purchases_unchanged()
    {
        var seededCart = ShoppingCartSeed.BuyersCartWithArchivedTour;
        var seededWallet = WalletSeed.BuyersWalletWithArchivedTourInCart;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var transactionCountBefore = arrangeContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id).Transactions.Count;
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var purchaseCountBefore = arrangeContext.Purchases.Count();

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, ProductSeed.ArchivedPaidTour.Price.Value));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items
            .Select(item => item.EntityId)
            .Should().BeEquivalentTo(seededCart.Items.Select(item => item.EntityId));
        var storedWallet = assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id);
        storedWallet.Balance.Should().Be(seededWallet.Balance);
        storedWallet.Transactions.Should().HaveCount(transactionCountBefore);
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.Purchases.Count().Should().Be(purchaseCountBefore);
    }

    [Fact]
    public async Task Paying_a_cart_with_a_treasure_hunt_that_is_not_published_in_games_is_rejected_and_leaves_the_cart_the_tokens_and_the_purchases_unchanged()
    {
        var seededCart = ShoppingCartSeed.BuyersCartWithDraftHunt;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var purchaseCountBefore = arrangeContext.Purchases.Count();

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, ProductSeed.PaidDraftHunt.Price.Value));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items
            .Select(item => item.EntityId)
            .Should().BeEquivalentTo(seededCart.Items.Select(item => item.EntityId));
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.Purchases.Count().Should().Be(purchaseCountBefore);
    }

    [Fact]
    public async Task Tourist_pays_a_published_paid_treasure_hunt_and_gets_a_token_and_a_purchase_record_and_an_empty_cart()
    {
        var seededCart = ShoppingCartSeed.BuyersCartWithPublishedHunt;
        var product = ProductSeed.PaidPublishedHunt;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var purchaseCountBefore = arrangeContext.Purchases.Count(purchase => purchase.TouristId == seededCart.TouristId);

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, product.Price.Value));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().BeEmpty();
        assertContext.PurchaseTokens
            .Where(token => token.TouristId == seededCart.TouristId)
            .Select(token => token.EntityId)
            .Should().BeEquivalentTo([product.EntityId]);
        assertContext.Purchases.Count(purchase => purchase.TouristId == seededCart.TouristId).Should().Be(purchaseCountBefore + 1);
    }

    [Fact]
    public async Task Paying_paid_tours_for_a_tourist_without_a_wallet_is_rejected_and_creates_no_wallet()
    {
        var seededCart = ShoppingCartSeed.CartWithTwoTours;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var walletCountBefore = arrangeContext.Wallets.Count();

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, CurrentTotalOfPaidTourAndSecondPaidTour));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
        assertContext.Wallets.Should().NotContain(wallet => wallet.TouristId == seededCart.TouristId);
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().HaveSameCount(seededCart.Items);
    }

    [Fact]
    public async Task Tourist_without_a_wallet_pays_a_cart_with_only_a_free_tour_and_gets_a_wallet_with_zero_balance_a_zero_EC_purchase_and_a_token()
    {
        var seededCart = ShoppingCartSeed.CartWithOnlyFreeTourOfTouristWithoutWallet;
        var product = ProductSeed.PublishedFreeTour;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");

        var response = await client.PostAsJsonAsync("/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, 0));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().BeEmpty();
        var storedWallet = assertContext.Wallets.Single(wallet => wallet.TouristId == seededCart.TouristId);
        storedWallet.Balance.Should().Be(0);
        storedWallet.Transactions.Should().ContainSingle(transaction =>
            transaction.Type == TransactionType.Purchase
            && transaction.EntityId == product.EntityId
            && transaction.Name == product.Name
            && transaction.Amount.Value == 0);
        assertContext.PurchaseTokens
            .Where(token => token.TouristId == seededCart.TouristId)
            .Select(token => token.EntityId)
            .Should().BeEquivalentTo([product.EntityId]);
    }

    [Fact]
    public async Task Buyer_owning_one_bundle_product_pays_the_lowered_price_gets_tokens_only_for_the_other_products_and_a_record_of_the_bundle_purchase()
    {
        var seededCart = ShoppingCartSeed.CartWithBundleOfBuyerOwningOneBundleProduct;
        var seededWallet = WalletSeed.WalletOfBundleBuyerOwningOneBundleProduct;
        var bundle = BundleSeed.PublishedBundleOfExplorer;
        var ownedProduct = ProductSeed.PaidTour;
        var loweredPrice = bundle.Price.Value - ownedProduct.Price.Value;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, loweredPrice));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().BeEmpty();
        assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id).Balance.Should().Be(seededWallet.Balance - loweredPrice);
        assertContext.PurchaseTokens
            .Where(token => token.TouristId == seededCart.TouristId)
            .Select(token => token.EntityId)
            .Should().BeEquivalentTo(bundle.ProductIds);
        assertContext.PurchasedBundles
            .Where(purchasedBundle => purchasedBundle.TouristId == seededCart.TouristId)
            .Select(purchasedBundle => new { purchasedBundle.BundleId, purchasedBundle.PaidPrice })
            .Should().BeEquivalentTo([new { BundleId = bundle.Id, PaidPrice = loweredPrice }]);
    }

    [Fact]
    public async Task Paying_a_bundle_no_longer_cheaper_than_its_products_is_rejected_and_creates_no_token_and_no_record_of_the_bundle_purchase()
    {
        var seededCart = ShoppingCartSeed.CartWithBundleNoLongerBelowSum;
        var seededWallet = WalletSeed.WalletOfBundleBuyerWithBundleNoLongerBelowSumInCart;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var purchasedBundleCountBefore = arrangeContext.PurchasedBundles.Count();

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, seededCart.Total));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items
            .Select(item => item.EntityId)
            .Should().BeEquivalentTo(seededCart.Items.Select(item => item.EntityId));
        assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id).Balance.Should().Be(seededWallet.Balance);
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.PurchasedBundles.Count().Should().Be(purchasedBundleCountBefore);
    }

    [Fact]
    public async Task Paying_a_cart_with_a_bundle_whose_tour_is_archived_in_exploration_is_rejected_and_leaves_the_cart_the_tokens_and_the_purchases_unchanged()
    {
        var seededCart = ShoppingCartSeed.CartWithBundleWithArchivedTour;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var purchaseCountBefore = arrangeContext.Purchases.Count();

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, seededCart.Total));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items
            .Select(item => item.EntityId)
            .Should().BeEquivalentTo(seededCart.Items.Select(item => item.EntityId));
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.Purchases.Count().Should().Be(purchaseCountBefore);
    }

    [Fact]
    public async Task Tourist_pays_a_tour_on_an_active_discount_with_a_coupon_and_pays_the_discounted_price_reduced_by_the_coupon()
    {
        var seededCart = ShoppingCartSeed.BuyersCartWithDiscountedTour;
        var seededWallet = WalletSeed.BuyersWalletWithDiscountedTourInCart;
        var coupon = CouponSeed.CartWideTwentyPercentCoupon;
        var couponDiscount = (int)Math.Floor(DiscountedSecondPaidTourPrice * coupon.DiscountPercentage / 100m);
        var paid = DiscountedSecondPaidTourPrice - couponDiscount;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(coupon.Code, null, DiscountedSecondPaidTourPrice));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var purchaseId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items.Should().BeEmpty();
        var storedWallet = assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id);
        storedWallet.Balance.Should().Be(seededWallet.Balance - paid);
        storedWallet.Transactions.Should().ContainSingle(transaction =>
            transaction.Type == TransactionType.Purchase
            && transaction.EntityId == ProductSeed.SecondPaidTour.EntityId
            && transaction.Name == ProductSeed.SecondPaidTour.Name
            && transaction.Amount.Value == paid);
        var purchase = assertContext.Purchases.Single(item => item.Id == purchaseId);
        purchase.Total.Should().Be(paid);
        purchase.CouponDiscount.Should().Be(couponDiscount);
    }

    [Fact]
    public async Task Paying_with_a_total_that_no_longer_matches_the_current_prices_is_rejected_and_leaves_the_cart_the_wallet_and_the_tokens_unchanged()
    {
        var seededCart = ShoppingCartSeed.BuyersCartWithEnoughEC;
        var seededWallet = WalletSeed.BuyersWalletWithEnoughEC;
        var client = Factory.CreateClientFor(seededCart.TouristId, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();

        var response = await client.PostAsJsonAsync(
            "/api/payment/cart/checkout", new CheckoutBenefitsDto(null, null, seededCart.Total));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts.Single(cart => cart.Id == seededCart.Id).Items
            .Select(item => new { item.EntityId, Price = item.Price.Value })
            .Should().BeEquivalentTo(seededCart.Items.Select(item => new { item.EntityId, Price = item.Price.Value }));
        var storedWallet = assertContext.Wallets.Single(wallet => wallet.Id == seededWallet.Id);
        storedWallet.Balance.Should().Be(seededWallet.Balance);
        storedWallet.Transactions.Should().HaveSameCount(seededWallet.Transactions);
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
    }

    [Fact]
    public async Task After_a_discount_ends_its_job_sets_the_full_price_of_its_product_in_every_cart_holding_it()
    {
        var discount = DiscountSeed.DiscountEndedEarlyBeforeItsEndDateOfExplorer;
        var product = ProductSeed.TourWithDiscountEndedEarly;
        var firstCart = ShoppingCartSeed.CartWithTourOfDiscountEndedEarlyAtDiscountedPrice;
        var secondCart = ShoppingCartSeed.SecondCartWithTourOfDiscountEndedEarlyAtDiscountedPrice;

        await Factory.RunJobHandlerAsync(DiscountEndJobHandler.JobKind, discount.Id);

        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.ShoppingCarts
            .Where(cart => cart.Id == firstCart.Id || cart.Id == secondCart.Id)
            .AsEnumerable()
            .SelectMany(cart => cart.Items)
            .Where(item => item.EntityId == product.EntityId)
            .Select(item => item.Price.Value)
            .Should().Equal(product.Price.Value, product.Price.Value);
    }

    [Fact]
    public async Task Anonymous_user_cannot_pay_a_cart()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync("/api/payment/cart/checkout", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_pay_a_cart()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync("/api/payment/cart/checkout", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

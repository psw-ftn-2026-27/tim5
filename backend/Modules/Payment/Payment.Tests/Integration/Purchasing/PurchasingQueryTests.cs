using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Bundles;
using Payment.Application.Purchasing;
using Payment.Contracts;
using Payment.Domain.Wallets;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Purchasing;

public class PurchasingQueryTests : BaseIntegrationTest
{
    public PurchasingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Purchase_is_confirmed_for_a_tourist_and_tour_with_a_purchase_token()
    {
        var token = PurchaseTokenSeed.PaidTourPurchasedByTouristWithoutCart;
        using var scope = Factory.Services.CreateScope();
        var paymentApi = scope.ServiceProvider.GetRequiredService<IPaymentApi>();

        var hasPurchased = await paymentApi.HasPurchasedAsync(token.TouristId, token.EntityId);

        hasPurchased.Should().BeTrue();
    }

    [Fact]
    public async Task Purchase_is_not_confirmed_for_a_tour_the_tourist_has_no_purchase_token_for()
    {
        var token = PurchaseTokenSeed.PaidTourPurchasedByTouristWithoutCart;
        using var scope = Factory.Services.CreateScope();
        var paymentApi = scope.ServiceProvider.GetRequiredService<IPaymentApi>();

        var hasPurchased = await paymentApi.HasPurchasedAsync(token.TouristId, ProductSeed.SecondPaidTour.EntityId);

        hasPurchased.Should().BeFalse();
    }

    [Fact]
    public async Task Tourist_sees_exactly_their_own_purchased_tours_with_the_name_from_the_purchase_and_the_time_from_the_token_from_newest_to_oldest()
    {
        var wallet = WalletSeed.WalletWithTwoPurchases;
        var client = Factory.CreateClientFor(wallet.TouristId, "explorer");
        var expected = PurchaseTokenSeed.All
            .Where(token => token.TouristId == wallet.TouristId)
            .OrderByDescending(token => token.PurchasedAt)
            .Select(token => new PurchasedTourDto(
                token.EntityId,
                wallet.Transactions
                    .Single(transaction => transaction.Type == TransactionType.Purchase && transaction.EntityId == token.EntityId)
                    .Name!,
                token.PurchasedAt))
            .ToList();

        var purchases = await client.GetFromJsonAsync<List<PurchasedTourDto>>("/api/payment/purchases", JsonOptions);

        purchases.Should().Equal(expected);
    }

    [Fact]
    public async Task Tourist_sees_zero_cost_purchased_tour_without_wallet_purchase_transaction()
    {
        var token = PurchaseTokenSeed.ZeroCostTourPurchasedWithoutWalletTransaction;
        var client = Factory.CreateClientFor(token.TouristId, "explorer");

        var purchases = await client.GetFromJsonAsync<List<PurchasedTourDto>>("/api/payment/purchases", JsonOptions);

        purchases.Should().ContainSingle(purchase =>
            purchase.EntityId == token.EntityId &&
            purchase.Name == ProductSeed.SecondPaidTour.Name &&
            purchase.PurchasedAt == token.PurchasedAt);
    }

    [Fact]
    public async Task Tourist_sees_their_purchased_bundle_with_its_name_products_paid_price_and_purchase_time()
    {
        var purchasedBundle = PurchasedBundleSeed.PublishedBundlePurchasedByTourist;
        var bundle = BundleSeed.PublishedBundleOfExplorer;
        var client = Factory.CreateClientFor(purchasedBundle.TouristId, "explorer");
        var expected = new PurchasedBundleDto(
            bundle.Id,
            bundle.Name,
            bundle.ProductIds
                .Select(productId => new BundleProductDto(productId, ProductSeed.All.Single(product => product.EntityId == productId).Name))
                .ToList(),
            purchasedBundle.PaidPrice,
            purchasedBundle.PurchasedAt);

        var purchasedBundles = await client.GetFromJsonAsync<List<PurchasedBundleDto>>("/api/payment/purchases/bundles", JsonOptions);

        purchasedBundles.Should().BeEquivalentTo([expected]);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_purchased_bundles()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/payment/purchases/bundles");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_purchased_bundles_as_a_tourist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/payment/purchases/bundles");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_purchased_tours()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/payment/purchases");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_purchased_tours_as_a_tourist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/payment/purchases");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

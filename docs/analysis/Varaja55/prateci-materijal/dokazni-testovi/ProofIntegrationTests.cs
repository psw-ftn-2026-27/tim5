using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Shopping;
using Payment.Domain.PlatformCommissions;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;
namespace Payment.Tests.Integration;
public class ProofIntegrationTests : BaseIntegrationTest
{
    public ProofIntegrationTests(PaymentApiFactory factory) : base(factory) { }
    private async Task<HttpResponseMessage> Pay(Guid tourist, string? coupon, int total) =>
        await Factory.CreateClientFor(tourist, "explorer").PostAsJsonAsync("/api/payment/cart/checkout", new CheckoutBenefitsDto(coupon, null, total));
    [Fact] public async Task P2()
    {
        var admin = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        (await admin.PutAsJsonAsync("/api/payment/commission", new Payment.Application.Commissioning.ChangeCommissionDto(35))).IsSuccessStatusCode.Should().BeTrue();
        (await Pay(ShoppingCartSeed.BuyersCartWithDiscountedTour.TouristId, null, 140)).StatusCode.Should().Be(HttpStatusCode.OK);
        using var db = Factory.CreateContext<PaymentDbContext>();
        db.EarningEntries.OrderByDescending(e => e.PurchasedAt).First().Commission.Value.Should().Be(35);
    }
    [Fact] public async Task P6()
    {
        (await Pay(ShoppingCartSeed.BuyersCartWithDiscountedTour.TouristId, null, 140)).StatusCode.Should().Be(HttpStatusCode.OK);
        using var db = Factory.CreateContext<PaymentDbContext>();
        db.EarningEntries.OrderByDescending(e => e.PurchasedAt).First().DiscountId.Should().Be(DiscountSeed.ActiveDiscountOfExplorer.Id);
    }
    [Fact] public async Task P9() =>
        (await Factory.CreateClientFor(Guid.NewGuid(), "explorer").PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(ProductSeed.ArchivedPaidTour.EntityId))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    [Fact] public async Task P10() =>
        (await Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer").PostAsJsonAsync("/api/payment/cart/items", new AddToCartDto(ProductSeed.PaidTour.EntityId))).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    [Fact] public async Task P11()
    {
        var response = await Pay(ShoppingCartSeed.CartWithBundleOfBuyerOwningOneBundleProduct.TouristId, null, 150);
        var id = await response.Content.ReadFromJsonAsync<Guid>();
        using var db = Factory.CreateContext<PaymentDbContext>();
        db.EarningEntries.Where(e => e.PurchaseId == id).Select(e => e.ProductId).ToList().Should().Equal(ProductSeed.SecondPaidTour.EntityId);
    }
    [Fact] public async Task P19()
    {
        var tourist = ShoppingCartSeed.CartWithBundleOfBuyerOwningOneBundleProduct.TouristId;
        (await Pay(tourist, CouponSeed.CartWideTwentyPercentCoupon.Code, 150)).StatusCode.Should().Be(HttpStatusCode.OK);
        using var db = Factory.CreateContext<PaymentDbContext>();
        db.PurchasedBundles.Single(b => b.TouristId == tourist).PaidPrice.Should().Be(120);
    }
}

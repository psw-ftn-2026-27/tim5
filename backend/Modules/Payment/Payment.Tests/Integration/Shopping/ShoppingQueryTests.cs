using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Shopping;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Shopping;

public class ShoppingQueryTests : BaseIntegrationTest
{
    private static readonly Guid TourWithoutProduct = Guid.Parse("00000000-0000-0000-0004-000000000099");

    public ShoppingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_sees_only_the_tours_in_their_own_cart_and_their_total_while_another_tourist_has_a_cart()
    {
        var seeded = ShoppingCartSeed.CartWithTwoTours;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");
        var expected = seeded.Items
            .Select(item => new OrderItemDto(item.EntityId, item.Name, item.Price.Value, null, null))
            .ToList();

        var cart = await client.GetFromJsonAsync<ShoppingCartDto>("/api/payment/cart", JsonOptions);

        cart!.Items.Should().BeEquivalentTo(expected);
        cart.Total.Should().Be(seeded.Items.Sum(item => item.Price.Value));
    }

    [Fact]
    public async Task Cart_shows_a_bundle_with_its_base_price_the_deduction_for_owned_products_and_the_lowered_price()
    {
        var seeded = ShoppingCartSeed.CartWithBundleOfBuyerOwningOneBundleProduct;
        var bundle = BundleSeed.PublishedBundleOfExplorer;
        var ownedProduct = ProductSeed.PaidTour;
        var loweredPrice = bundle.Price.Value - ownedProduct.Price.Value;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var cart = await client.GetFromJsonAsync<ShoppingCartDto>("/api/payment/cart", JsonOptions);

        cart!.Items.Should().BeEquivalentTo([
            new OrderItemDto(bundle.Id, bundle.Name, loweredPrice, bundle.Price.Value, ownedProduct.Price.Value)
        ]);
        cart.Total.Should().Be(loweredPrice);
    }

    [Fact]
    public async Task Checkout_preview_takes_the_coupon_off_the_lowered_bundle_price()
    {
        var seeded = ShoppingCartSeed.CartWithBundleOfBuyerOwningOneBundleProduct;
        var coupon = CouponSeed.CartWideTwentyPercentCoupon;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");

        var preview = await client.GetFromJsonAsync<CheckoutPreviewDto>(
            $"/api/payment/cart/checkout-preview?couponCode={coupon.Code}",
            JsonOptions);

        preview!.CartTotal.Should().Be(150);
        preview.CouponDiscount.Should().Be(30);
        preview.Total.Should().Be(120);
    }

    [Fact]
    public async Task Tourist_without_a_cart_sees_no_tours_and_a_total_of_zero()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var cart = await client.GetFromJsonAsync<ShoppingCartDto>("/api/payment/cart", JsonOptions);

        cart!.Items.Should().BeEmpty();
        cart.Total.Should().Be(0);
    }

    [Fact]
    public async Task Product_of_a_tour_without_a_product_is_rejected_as_not_existing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/payment/products/{TourWithoutProduct}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Product_that_is_archived_is_rejected_as_not_existing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/payment/products/{ProductSeed.ArchivedPaidTour.EntityId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

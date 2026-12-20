using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Payment.Contracts;
using Payment.Tests.Integration.Seeds;
using Xunit;

namespace Payment.Tests.Integration.Listing;

public class ListingQueryTests : BaseIntegrationTest
{
    private static readonly Guid TourWithoutProduct = Guid.Parse("00000000-0000-0000-0004-000000000099");

    public ListingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Prices_are_returned_for_paid_and_free_tours_and_a_tour_without_a_product_is_left_out()
    {
        using var scope = Factory.Services.CreateScope();
        var paymentApi = scope.ServiceProvider.GetRequiredService<IPaymentApi>();

        var prices = await paymentApi.GetTourPricesAsync(
            [ProductSeed.PaidTour.EntityId, ProductSeed.FreeTour.EntityId, TourWithoutProduct]);

        prices.Should().Contain(ProductSeed.PaidTour.EntityId, ProductSeed.PaidTour.Price.Value);
        prices.Should().Contain(ProductSeed.FreeTour.EntityId, 0);
        prices.Should().NotContainKey(TourWithoutProduct);
    }

    [Fact]
    public async Task Price_details_give_the_discounted_price_and_the_percentage_only_for_tours_on_an_active_discount()
    {
        using var scope = Factory.Services.CreateScope();
        var paymentApi = scope.ServiceProvider.GetRequiredService<IPaymentApi>();
        var activeDiscount = DiscountSeed.ActiveDiscountOfExplorer;
        var discountedTour = ProductSeed.SecondPaidTour;
        var expected = new Dictionary<Guid, TourPriceDto>
        {
            [discountedTour.EntityId] = new(
                discountedTour.Price.Value, activeDiscount.Percentage.ApplyTo(discountedTour.Price).Value, activeDiscount.Percentage.Value),
            [ProductSeed.PaidTour.EntityId] = new(ProductSeed.PaidTour.Price.Value, null, null),
            [ProductSeed.ArchivedPaidTour.EntityId] = new(ProductSeed.ArchivedPaidTour.Price.Value, null, null),
            [ProductSeed.TourWithDiscountEndedEarly.EntityId] = new(ProductSeed.TourWithDiscountEndedEarly.Price.Value, null, null),
            [ProductSeed.FreeTour.EntityId] = new(0, null, null)
        };

        var prices = await paymentApi.GetTourPriceDetailsAsync([.. expected.Keys, TourWithoutProduct]);

        prices.Should().BeEquivalentTo(expected);
    }
}

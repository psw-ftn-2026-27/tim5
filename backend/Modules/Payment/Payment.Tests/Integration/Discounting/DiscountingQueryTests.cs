using FluentAssertions;
using System.Net.Http.Json;
using Payment.Application.Discounting;
using Payment.Domain.Discounts;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Discounting;

public class DiscountingQueryTests : BaseIntegrationTest
{
    public DiscountingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task An_author_sees_only_their_discounts_with_the_seeded_states()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = DiscountSeed.All
            .Where(discount => discount.OwnerId == WellKnownUsers.Explorer)
            .Select(discount => discount.Id);

        var result = await client.GetFromJsonAsync<List<DiscountDto>>("/api/payment/discounts", JsonOptions);

        result!.Select(discount => discount.Id).Should().BeEquivalentTo(expectedIds);
        result!.Single(discount => discount.Id == DiscountSeed.ScheduledDiscountOfExplorer.Id).State.Should().Be(DiscountState.Scheduled);
        result!.Single(discount => discount.Id == DiscountSeed.ActiveDiscountOfExplorer.Id).State.Should().Be(DiscountState.Active);
        result!.Single(discount => discount.Id == DiscountSeed.EndedDiscountOfExplorer.Id).State.Should().Be(DiscountState.Ended);
    }

    [Fact]
    public async Task An_author_sees_only_their_products_that_are_not_free_as_discountable()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = ProductSeed.All
            .Where(product => product.OwnerId == WellKnownUsers.Explorer && product.Price.Value != 0)
            .Select(product => product.EntityId);

        var result = await client.GetFromJsonAsync<List<DiscountableProductDto>>("/api/payment/discounts/products", JsonOptions);

        result!.Select(product => product.ProductId).Should().BeEquivalentTo(expectedIds);
    }
}

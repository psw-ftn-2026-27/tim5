using FluentAssertions;
using System.Net;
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

    [Fact]
    public async Task An_author_sees_the_sales_of_each_product_before_and_during_an_ended_discount_with_the_total_and_the_note()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discount = DiscountSeed.EndedDiscountWithSalesOfExplorer;
        var start = discount.Period.StartDate;
        var end = discount.Period.EndDate;
        var days = end.DayNumber - start.DayNumber + 1;
        var expectedProducts = ProductSeed.All
            .Where(product => discount.ProductIds.Contains(product.EntityId))
            .Select(product =>
            {
                var beforeStart = product.ListedAt > start.AddDays(-days) ? product.ListedAt.Value : start.AddDays(-days);
                return new DiscountProductResultDto(
                    product.EntityId,
                    product.Name,
                    CountPurchases(product.EntityId, beforeStart, start.AddDays(-1)),
                    start.DayNumber - beforeStart.DayNumber,
                    CountPurchases(product.EntityId, start, end),
                    days,
                    beforeStart > start.AddDays(-days));
            })
            .ToList();

        var result = await client.GetFromJsonAsync<DiscountResultsDto>($"/api/payment/discounts/{discount.Id}/results", JsonOptions);

        result!.Percentage.Should().Be(discount.Percentage.Value);
        result.StartDate.Should().Be(start);
        result.EndDate.Should().Be(end);
        result.EndedEarly.Should().BeFalse();
        result.Products.Should().BeEquivalentTo(expectedProducts);
        result.TotalSalesBefore.Should().Be(expectedProducts.Sum(product => product.SalesBefore));
        result.TotalSalesDuring.Should().Be(expectedProducts.Sum(product => product.SalesDuring));
        result.IsIncomplete.Should().Be(expectedProducts.Any(product => product.IsBeforeShorter));
    }

    [Fact]
    public async Task An_author_cannot_see_the_results_of_another_authors_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/payment/discounts/{DiscountSeed.EndedDiscountWithSalesOfExplorer.Id}/results");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task An_anonymous_user_cannot_see_the_results_of_a_discount()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/payment/discounts/{DiscountSeed.EndedDiscountWithSalesOfExplorer.Id}/results");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_administrator_cannot_see_the_results_of_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/payment/discounts/{DiscountSeed.EndedDiscountWithSalesOfExplorer.Id}/results");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static int CountPurchases(Guid entityId, DateOnly from, DateOnly to)
    {
        return TourPurchaseTokenSeed.All.Count(token =>
            token.EntityId == entityId
            && DateOnly.FromDateTime(token.PurchasedAt) >= from
            && DateOnly.FromDateTime(token.PurchasedAt) <= to);
    }
}

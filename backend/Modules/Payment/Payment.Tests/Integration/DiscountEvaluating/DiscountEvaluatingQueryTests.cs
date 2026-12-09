using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using Payment.Application.DiscountEvaluating;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.DiscountEvaluating;

public class DiscountEvaluatingQueryTests : BaseIntegrationTest
{
    public DiscountEvaluatingQueryTests(PaymentApiFactory factory) : base(factory) { }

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

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.SalesReporting;
using Payment.Domain.EarningEntries;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.SalesReporting;

public class SalesReportingQueryTests : BaseIntegrationTest
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);
    private static readonly DateOnly StartOfLast30Days = Today.AddDays(-29);

    public SalesReportingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Earnings_before_reductions_add_up_the_author_shares_at_full_price_rounded_down_and_after_reductions_the_author_shares()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var entries = EntriesInLast30Days(WellKnownUsers.Explorer);

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales", JsonOptions);

        overview!.EarningsBeforeReductions.Should().Be(entries.Sum(entry => Share(entry.FullPrice, entry)));
        overview.EarningsAfterReductions.Should().Be(entries.Sum(entry => entry.AuthorShare));
    }

    [Fact]
    public async Task Each_discount_and_coupon_shows_how_much_it_lowered_the_author_share_and_in_how_many_purchases()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discounted = EarningEntrySeed.RecentSaleWithDiscountAndCouponOfExplorer;
        var cartWideCouponed = EntriesInLast30Days(WellKnownUsers.Explorer)
            .Where(entry => entry.CouponId == CouponSeed.CartWideTwentyPercentCoupon.Id)
            .ToList();
        var productCouponed = EarningEntrySeed.RecentSaleWithCouponAtOddCommissionOfExplorer;

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales", JsonOptions);

        overview!.Discounts.Select(effect => (effect.DiscountId, effect.AuthorShareReduction, effect.SalesCount))
            .Should().BeEquivalentTo([
                (DiscountSeed.ActiveDiscountOfExplorer.Id,
                    Share(discounted.FullPrice, discounted) - Share(discounted.PriceBeforeCoupon!.Value, discounted), 1),
                (DiscountSeed.EndedDiscountWithSalesOfExplorer.Id, 0, 1)]);
        overview.Coupons.Select(effect => (effect.CouponId, effect.AuthorShareReduction, effect.SalesCount))
            .Should().BeEquivalentTo([
                (CouponSeed.CartWideTwentyPercentCoupon.Id,
                    cartWideCouponed.Sum(entry => Share(entry.PriceBeforeCoupon ?? entry.FullPrice, entry) - entry.AuthorShare),
                    cartWideCouponed.Select(entry => entry.PurchaseId).Distinct().Count()),
                (CouponSeed.ExplorersCoupon.Id,
                    Share(productCouponed.PriceBeforeCoupon!.Value, productCouponed) - productCouponed.AuthorShare, 1)]);
    }

    [Fact]
    public async Task Sales_through_a_bundle_are_counted_and_added_up_apart_from_single_sales()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var entries = EntriesInLast30Days(WellKnownUsers.Explorer);
        var singleEntries = entries.Where(entry => entry.BundleId is null).ToList();
        var bundleEntries = entries.Where(entry => entry.BundleId is not null).ToList();

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales", JsonOptions);

        overview!.SingleSales.Should().Be(new SalesChannelDto(singleEntries.Count, singleEntries.Sum(entry => entry.AuthorShare)));
        overview.BundleSales.Should().Be(new SalesChannelDto(
            bundleEntries.Select(entry => (entry.PurchaseId, entry.BundleId)).Distinct().Count(),
            bundleEntries.Sum(entry => entry.AuthorShare)));
    }

    [Fact]
    public async Task The_average_purchase_amount_includes_other_authors_items_of_the_same_purchase()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var purchaseIds = EntriesInLast30Days(WellKnownUsers.Explorer).Select(entry => entry.PurchaseId).Distinct().ToList();

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales", JsonOptions);

        overview!.AveragePurchaseAmount.Should().Be(AveragePurchaseAmount(purchaseIds));
    }

    [Fact]
    public async Task A_day_without_sales_earns_zero_in_the_trend()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var dayWithoutSales = Today.AddDays(-2);

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales", JsonOptions);

        overview!.DailyEarnings.Should().ContainSingle(day => day.Date == dayWithoutSales)
            .Which.Earnings.Should().Be(0);
    }

    [Fact]
    public async Task With_a_product_selected_the_average_purchase_amount_covers_only_purchases_of_that_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var productId = ProductSeed.SecondPaidTour.EntityId;
        var purchaseIds = EntriesInLast30Days(WellKnownUsers.Explorer)
            .Where(entry => entry.ProductId == productId)
            .Select(entry => entry.PurchaseId)
            .Distinct()
            .ToList();

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>($"/api/payment/sales?productId={productId}", JsonOptions);

        overview!.AveragePurchaseAmount.Should().Be(AveragePurchaseAmount(purchaseIds));
    }

    [Fact]
    public async Task An_author_does_not_see_the_sales_of_other_authors()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var entries = EntriesInLast30Days(WellKnownUsers.SecondExplorer);

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales", JsonOptions);

        overview!.EarningsAfterReductions.Should().Be(entries.Sum(entry => entry.AuthorShare));
        overview.Discounts.Should().BeEmpty();
        overview.Coupons.Should().BeEmpty();
    }

    [Fact]
    public async Task Without_a_chosen_period_the_overview_covers_the_last_30_days()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales", JsonOptions);

        overview!.DailyEarnings.Select(day => day.Date).Should().Equal(
            Enumerable.Range(0, Today.DayNumber - StartOfLast30Days.DayNumber + 1).Select(offset => StartOfLast30Days.AddDays(offset)));
        overview.EarningsAfterReductions.Should().Be(EntriesInLast30Days(WellKnownUsers.Explorer).Sum(entry => entry.AuthorShare));
    }

    [Fact]
    public async Task A_period_starting_more_than_12_months_ago_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var from = Today.AddMonths(-12).AddDays(-1);

        var response = await client.GetAsync($"/api/payment/sales?from={from:yyyy-MM-dd}&to={Today:yyyy-MM-dd}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private static List<EarningEntry> EntriesInLast30Days(Guid authorId)
    {
        return EarningEntrySeed.All
            .Where(entry => entry.AuthorId == authorId && DateOnly.FromDateTime(entry.PurchasedAt) >= StartOfLast30Days)
            .ToList();
    }

    private static decimal AveragePurchaseAmount(List<Guid> purchaseIds)
    {
        var amounts = purchaseIds
            .Select(purchaseId => EarningEntrySeed.All.Where(entry => entry.PurchaseId == purchaseId).Sum(entry => entry.PaidPrice))
            .ToList();
        return Math.Round((decimal)amounts.Sum() / amounts.Count, 2);
    }

    private static int Share(int price, EarningEntry entry) => price * (100 - entry.Commission.Value) / 100;
}

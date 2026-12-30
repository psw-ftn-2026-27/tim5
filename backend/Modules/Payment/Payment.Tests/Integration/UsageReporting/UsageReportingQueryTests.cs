using System.Net.Http.Json;
using Exploration.Domain.TourExecutions;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Games.Domain.TreasureHuntAttempts;
using Games.Tests.Integration.Seeds;
using Payment.Application.UsageReporting;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.UsageReporting;

public class UsageReportingQueryTests : BaseIntegrationTest
{
    public UsageReportingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task An_author_sees_each_sold_product_with_its_single_and_bundle_buyers_counted_once_and_how_many_of_them_started_and_completed_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expected = ExpectedProducts(WellKnownUsers.Explorer);

        var overview = await client.GetFromJsonAsync<UsageOverviewDto>("/api/payment/usage", JsonOptions);

        overview!.Products.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task An_author_does_not_see_the_products_and_bundles_of_other_authors()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var ownProductIds = ProductSeed.All
            .Where(product => product.OwnerId == WellKnownUsers.Explorer)
            .Select(product => product.EntityId)
            .ToList();
        var ownBundleIds = BundleSeed.All
            .Where(bundle => bundle.OwnerId == WellKnownUsers.Explorer)
            .Select(bundle => bundle.Id)
            .ToList();

        var overview = await client.GetFromJsonAsync<UsageOverviewDto>("/api/payment/usage", JsonOptions);

        overview!.Products.Select(product => product.ProductId)
            .Should().NotContain(ProductSeed.OtherOwnersTour.EntityId)
            .And.OnlyContain(productId => ownProductIds.Contains(productId));
        overview.Bundles.Select(bundle => bundle.BundleId)
            .Should().OnlyContain(bundleId => ownBundleIds.Contains(bundleId));
    }

    private static List<ProductUsageDto> ExpectedProducts(Guid authorId)
    {
        var products = ProductSeed.All
            .Where(product => product.OwnerId == authorId)
            .ToDictionary(product => product.EntityId);

        return PurchaseTokenSeed.All
            .Where(token => products.ContainsKey(token.EntityId))
            .GroupBy(token => token.EntityId)
            .Select(tokens =>
            {
                var buyerIds = tokens.Select(token => token.TouristId).Distinct().ToList();
                var usage = StartedBy(tokens.Key).Where(started => buyerIds.Contains(started.UserId)).ToList();
                var ratings = usage.Where(started => started.Rating is not null).Select(started => started.Rating!.Value).ToList();
                return new ProductUsageDto(
                    tokens.Key,
                    products[tokens.Key].Name,
                    products[tokens.Key].Price.Value,
                    buyerIds.Count,
                    100m * usage.Count / buyerIds.Count,
                    100m * usage.Count(started => started.Completed) / buyerIds.Count,
                    ratings.Count == 0 ? null : (decimal)ratings.Sum() / ratings.Count);
            })
            .ToList();
    }

    // Who started a tour or a hunt, as the Exploration and Games seeds make their modules report it.
    private static List<(Guid UserId, bool Completed, int? Rating)> StartedBy(Guid entityId)
    {
        var tourStarts = TourExecutionSeed.All
            .Where(execution => execution.TourId == entityId)
            .GroupBy(execution => execution.TouristId)
            .Select(executions => (
                executions.Key,
                executions.Any(execution => execution.Status == TourExecutionStatus.Completed),
                TourReviewSeed.All
                    .Where(review => review.TourId == entityId && review.TouristId == executions.Key)
                    .Select(review => (int?)review.Rating.Value)
                    .SingleOrDefault()));

        var huntStarts = TreasureHuntAttemptSeed.All
            .Where(attempt => attempt.HuntId == entityId)
            .Select(attempt => (attempt.UserId, Completed: attempt.Status == AttemptStatus.Completed))
            .Concat(TeamRunSeed.All
                .Where(run => run.HuntId == entityId)
                .SelectMany(run => run.MemberIds.Select(memberId => (UserId: memberId, Completed: run.ArrivedAt is not null))))
            .GroupBy(played => played.UserId)
            .Select(played => (played.Key, played.Any(one => one.Completed), (int?)null));

        return tourStarts.Concat(huntStarts).ToList();
    }
}

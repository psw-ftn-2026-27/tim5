using FluentAssertions;
using Payment.Domain.Usage;
using Xunit;

namespace Payment.Tests.Unit.Usage;

public class UsageSummarizerTests
{
    private static readonly Guid TourId = Guid.Parse("00000000-0000-0000-0000-000000000101");
    private static readonly Guid HuntId = Guid.Parse("00000000-0000-0000-0000-000000000102");
    private static readonly Guid BundleId = Guid.Parse("00000000-0000-0000-0000-000000000201");

    [Fact]
    public void Started_and_completed_percentages_are_relative_to_the_buyers_and_a_tourist_who_is_not_a_buyer_is_not_counted()
    {
        var buyers = CreateUserIds(4);
        var notABuyer = Guid.NewGuid();
        var records = new List<UsageRecord>
        {
            new(TourId, buyers[0], true, null),
            new(TourId, buyers[1], false, null),
            new(TourId, notABuyer, true, null)
        };

        var summary = new UsageSummarizer().Summarize([new ProductBuyers(TourId, buyers)], [], records);

        summary.Products.Single().Should().BeEquivalentTo(new { BuyerCount = 4, StartedPercentage = 50m, CompletedPercentage = 25m });
    }

    [Fact]
    public void The_average_rating_is_the_average_of_the_buyers_who_rated_and_a_product_without_ratings_has_none()
    {
        var tourBuyers = CreateUserIds(3);
        var huntBuyers = CreateUserIds(2);
        var records = new List<UsageRecord>
        {
            new(TourId, tourBuyers[0], true, 5),
            new(TourId, tourBuyers[1], true, 2),
            new(TourId, tourBuyers[2], false, null),
            new(TourId, Guid.NewGuid(), true, 1),
            new(HuntId, huntBuyers[0], true, null)
        };

        var summary = new UsageSummarizer().Summarize(
            [new ProductBuyers(TourId, tourBuyers), new ProductBuyers(HuntId, huntBuyers)], [], records);

        summary.Products.Select(usage => (usage.EntityId, usage.AverageRating))
            .Should().BeEquivalentTo([(TourId, (decimal?)3.5m), (HuntId, (decimal?)null)]);
    }

    [Theory]
    [InlineData(true, true, 1, 0, 0)]
    [InlineData(true, false, 0, 1, 0)]
    [InlineData(false, false, 0, 0, 1)]
    public void A_bundle_buyer_who_completed_all_some_or_none_of_its_products_is_counted_as_such(
        bool completedTour, bool completedHunt, int expectedAll, int expectedSome, int expectedNone)
    {
        var buyer = Guid.NewGuid();
        var records = new List<UsageRecord>
        {
            new(TourId, buyer, completedTour, null),
            new(HuntId, buyer, completedHunt, null)
        };

        var summary = new UsageSummarizer().Summarize(
            [], [new BundleBuyers(BundleId, [TourId, HuntId], [buyer])], records);

        summary.Bundles.Single().Should().BeEquivalentTo(new
        {
            CompletedAllCount = expectedAll,
            CompletedSomeCount = expectedSome,
            CompletedNoneCount = expectedNone
        });
    }

    [Fact]
    public void At_most_three_products_with_the_highest_share_of_buyers_who_did_not_start_them_are_highlighted()
    {
        var products = new List<(Guid EntityId, int StartedCount)>
        {
            (Guid.NewGuid(), 4),
            (Guid.NewGuid(), 0),
            (Guid.NewGuid(), 3),
            (Guid.NewGuid(), 1),
            (Guid.NewGuid(), 2)
        };
        var (buyers, records) = CreateProducts(products, 5);

        var summary = new UsageSummarizer().Summarize(buyers, [], records);

        summary.HighlightedProducts.Select(usage => usage.EntityId)
            .Should().Equal(products[1].EntityId, products[3].EntityId, products[4].EntityId);
    }

    [Fact]
    public void A_product_with_fewer_than_five_buyers_or_without_a_buyer_who_did_not_start_it_is_not_highlighted()
    {
        var fewBuyers = Guid.NewGuid();
        var everyoneStarted = Guid.NewGuid();
        var (fewBuyersBuyers, fewBuyersRecords) = CreateProducts([(fewBuyers, 0)], 4);
        var (everyoneStartedBuyers, everyoneStartedRecords) = CreateProducts([(everyoneStarted, 5)], 5);

        var summary = new UsageSummarizer().Summarize(
            [.. fewBuyersBuyers, .. everyoneStartedBuyers], [], [.. fewBuyersRecords, .. everyoneStartedRecords]);

        summary.HighlightedProducts.Should().BeEmpty();
    }

    private static List<Guid> CreateUserIds(int count)
    {
        return Enumerable.Range(0, count).Select(_ => Guid.NewGuid()).ToList();
    }

    // Every product gets the same number of buyers, of whom the first ones started it.
    private static (List<ProductBuyers> Buyers, List<UsageRecord> Records) CreateProducts(
        IReadOnlyList<(Guid EntityId, int StartedCount)> products, int buyerCount)
    {
        var buyers = new List<ProductBuyers>();
        var records = new List<UsageRecord>();
        foreach (var (entityId, startedCount) in products)
        {
            var buyerIds = CreateUserIds(buyerCount);
            buyers.Add(new ProductBuyers(entityId, buyerIds));
            records.AddRange(buyerIds.Take(startedCount).Select(buyerId => new UsageRecord(entityId, buyerId, false, null)));
        }

        return (buyers, records);
    }
}

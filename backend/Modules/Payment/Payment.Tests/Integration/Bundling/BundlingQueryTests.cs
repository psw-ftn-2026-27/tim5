using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Bundling;
using Payment.Domain.Bundles;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Bundling;

public class BundlingQueryTests : BaseIntegrationTest
{
    public BundlingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task An_owner_sees_only_their_available_products_that_are_not_bundles_as_bundleable()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var bundleIds = BundleSeed.All.Select(bundle => bundle.Id).ToList();
        var expectedIds = ProductSeed.All
            .Where(product => product.OwnerId == WellKnownUsers.Explorer && product.EntityId != ProductSeed.ArchivedPaidTour.EntityId)
            .Where(product => !bundleIds.Contains(product.EntityId))
            .Select(product => product.EntityId);

        var result = (await client.GetFromJsonAsync<List<BundleableProductDto>>("/api/payment/bundles/products", JsonOptions))!;

        result.Select(product => product.ProductId).Should().BeEquivalentTo(expectedIds);
        result.Select(product => product.ProductId).Should().NotContain(BundleSeed.PublishedBundleOfExplorer.Id);
    }

    [Fact]
    public async Task An_owner_sees_the_current_sum_and_a_warning_only_with_published_bundles_no_longer_priced_below_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var currentSum = ProductSeed.PaidTour.Price.Value + ProductSeed.SecondPaidTour.Price.Value;
        var draftIds = BundleSeed.All
            .Where(bundle => bundle.OwnerId == WellKnownUsers.Explorer && bundle.Status == BundleStatus.Draft)
            .Select(bundle => bundle.Id);

        var result = (await client.GetFromJsonAsync<List<BundleDto>>("/api/payment/bundles", JsonOptions))!;

        var noLongerBelow = result.Single(bundle => bundle.Id == BundleSeed.PublishedBundleNoLongerBelowCurrentSum.Id);
        noLongerBelow.CurrentProductPriceSum.Should().Be(currentSum);
        noLongerBelow.IsPriceNoLongerBelowSum.Should().BeTrue();
        var stillBelow = result.Single(bundle => bundle.Id == BundleSeed.PublishedBundleOfExplorer.Id);
        stillBelow.CurrentProductPriceSum.Should().Be(currentSum);
        stillBelow.IsPriceNoLongerBelowSum.Should().BeFalse();
        var drafts = result.Where(bundle => draftIds.Contains(bundle.Id)).ToList();
        drafts.Select(bundle => bundle.Id).Should().BeEquivalentTo(draftIds);
        drafts.Should().OnlyContain(bundle => bundle.CurrentProductPriceSum == null && bundle.IsPriceNoLongerBelowSum == null);
    }
}

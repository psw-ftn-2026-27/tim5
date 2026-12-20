using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Games.Tests.Integration.Seeds;
using Payment.Application.BundleBrowsing;
using Payment.Domain.Bundles;
using Payment.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.BundleBrowsing;

public class BundleBrowsingQueryTests : BaseIntegrationTest
{
    public BundleBrowsingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task A_buyer_finds_only_published_bundles_whose_name_contains_the_text_in_any_letter_case()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = BundleSeed.All
            .Where(bundle => bundle.Status == BundleStatus.Published)
            .Where(bundle => bundle.Name.Contains("tvrdjav", StringComparison.OrdinalIgnoreCase))
            .Select(bundle => bundle.Id);

        var result = (await client.GetFromJsonAsync<PageResult<OfferedBundleDto>>(
            "/api/payment/offer?name=TVRDJAV&pageSize=100", JsonOptions))!;

        result.Items.Select(bundle => bundle.Id).Should().BeEquivalentTo(expectedIds);
    }

    [Fact]
    public async Task A_buyer_searching_near_a_tour_start_finds_its_bundle_and_not_a_bundle_whose_products_all_start_far_away()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourStart = TourSeed.PublishedVineyards.KeyPoints[0].Location;

        var result = (await client.GetFromJsonAsync<PageResult<OfferedBundleDto>>(
            AreaUrl(tourStart.Latitude, tourStart.Longitude, 1), JsonOptions))!;

        result.Items.Select(bundle => bundle.Id).Should().Contain(BundleSeed.PublishedBundleOfExplorer.Id);
        result.Items.Select(bundle => bundle.Id).Should().NotContain(BundleSeed.PublishedBundleWithDraftHunt.Id);
    }

    [Fact]
    public async Task A_buyer_searching_near_a_treasure_hunt_start_finds_its_bundle_and_not_a_bundle_whose_products_all_start_far_away()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var huntStart = TreasureHuntSeed.PublishedCityCenterHunt.Quiz!.Location;

        var result = (await client.GetFromJsonAsync<PageResult<OfferedBundleDto>>(
            AreaUrl(huntStart.Latitude, huntStart.Longitude, 1), JsonOptions))!;

        result.Items.Select(bundle => bundle.Id).Should().Contain(BundleSeed.PublishedBundleWithDraftHunt.Id);
        result.Items.Select(bundle => bundle.Id).Should().NotContain(BundleSeed.PublishedBundleOfExplorer.Id);
    }

    [Fact]
    public async Task A_buyer_sorting_by_price_descending_sees_the_most_expensive_published_bundle_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var mostExpensive = BundleSeed.All
            .Where(bundle => bundle.Status == BundleStatus.Published)
            .MaxBy(bundle => bundle.Price.Value)!;

        var result = (await client.GetFromJsonAsync<PageResult<OfferedBundleDto>>(
            "/api/payment/offer?sort=PriceDescending&pageSize=100", JsonOptions))!;

        result.Items.First().Id.Should().Be(mostExpensive.Id);
        result.Items.Should().BeInDescendingOrder(bundle => bundle.Price);
    }

    [Fact]
    public async Task An_anonymous_user_cannot_search_the_bundle_offer()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/payment/offer");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_administrator_cannot_search_the_bundle_offer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/payment/offer");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static string AreaUrl(double latitude, double longitude, double radiusKm)
    {
        return string.Create(CultureInfo.InvariantCulture,
            $"/api/payment/offer?latitude={latitude}&longitude={longitude}&radiusKm={radiusKm}&pageSize=100");
    }
}

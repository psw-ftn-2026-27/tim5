using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Bundling;
using Payment.Domain.Bundles;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Bundling;

public class BundlingCommandTests : BaseIntegrationTest
{
    public BundlingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task An_owner_creates_a_draft_bundle_from_their_products()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var dto = new SaveBundleDto("Tvrdjava i kej", 120, [ProductSeed.PaidTour.EntityId, ProductSeed.FreeTour.EntityId]);
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var bundlesBefore = arrangeContext.Bundles.Count();

        var response = await client.PostAsJsonAsync("/api/payment/bundles", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var created = await response.Content.ReadFromJsonAsync<CreatedBundleDto>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Count().Should().Be(bundlesBefore + 1);
        var stored = assertContext.Bundles.Single(bundle => bundle.Id == created!.Id);
        stored.OwnerId.Should().Be(WellKnownUsers.Explorer);
        stored.Name.Should().Be("Tvrdjava i kej");
        stored.Price.Value.Should().Be(120);
        stored.Status.Should().Be(BundleStatus.Draft);
        stored.ProductIds.Should().Equal(ProductSeed.PaidTour.EntityId, ProductSeed.FreeTour.EntityId);
    }

    [Fact]
    public async Task An_administrator_creates_a_bundle_from_their_products()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SaveBundleDto("Potrage Petrovaradina", 60, [ProductSeed.PaidProductUnknownToExploration.EntityId]);
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var bundlesBefore = arrangeContext.Bundles.Count();

        var response = await client.PostAsJsonAsync("/api/payment/bundles", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var created = await response.Content.ReadFromJsonAsync<CreatedBundleDto>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Count().Should().Be(bundlesBefore + 1);
        var stored = assertContext.Bundles.Single(bundle => bundle.Id == created!.Id);
        stored.OwnerId.Should().Be(WellKnownUsers.Administrator);
        stored.Status.Should().Be(BundleStatus.Draft);
        stored.ProductIds.Should().Equal(ProductSeed.PaidProductUnknownToExploration.EntityId);
    }

    [Fact]
    public async Task An_owner_cannot_create_a_bundle_with_a_product_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var missingProductId = Guid.Parse("00000000-0000-0000-0009-000000000099");
        var dto = new SaveBundleDto("Tvrdjava i nepoznato", 100, [ProductSeed.PaidTour.EntityId, missingProductId]);
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var bundlesBefore = arrangeContext.Bundles.Count();

        var response = await client.PostAsJsonAsync("/api/payment/bundles", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Count().Should().Be(bundlesBefore);
    }

    [Fact]
    public async Task An_owner_cannot_create_a_bundle_priced_at_the_sum_of_its_products()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var fullPrice = ProductSeed.PaidTour.Price.Value + ProductSeed.SecondPaidTour.Price.Value;
        var dto = new SaveBundleDto("Tvrdjava i sinagoga", fullPrice, [ProductSeed.PaidTour.EntityId, ProductSeed.SecondPaidTour.EntityId]);
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var bundlesBefore = arrangeContext.Bundles.Count();

        var response = await client.PostAsJsonAsync("/api/payment/bundles", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Count().Should().Be(bundlesBefore);
    }

    [Fact]
    public async Task An_anonymous_user_cannot_create_a_bundle()
    {
        var client = Factory.CreateClient();
        var dto = new SaveBundleDto("Tvrdjava i kej", 120, [ProductSeed.PaidTour.EntityId, ProductSeed.FreeTour.EntityId]);

        var response = await client.PostAsJsonAsync("/api/payment/bundles", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_owner_changes_their_draft_bundle()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var bundleId = BundleSeed.DraftBundleOfExplorer.Id;
        var dto = new SaveBundleDto("Sinagoga i kej", 150, [ProductSeed.SecondPaidTour.EntityId, ProductSeed.FreeTour.EntityId]);

        var response = await client.PutAsJsonAsync($"/api/payment/bundles/{bundleId}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Bundles.Single(bundle => bundle.Id == bundleId);
        stored.Name.Should().Be("Sinagoga i kej");
        stored.Price.Value.Should().Be(150);
        stored.ProductIds.Should().Equal(ProductSeed.SecondPaidTour.EntityId, ProductSeed.FreeTour.EntityId);
    }

    [Fact]
    public async Task An_owner_cannot_change_another_owners_bundle()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var foreign = BundleSeed.DraftBundleOfExplorer;
        var dto = new SaveBundleDto("Sremski Karlovci", 100, [ProductSeed.OtherOwnersTour.EntityId]);

        var response = await client.PutAsJsonAsync($"/api/payment/bundles/{foreign.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Bundles.Single(bundle => bundle.Id == foreign.Id);
        stored.Name.Should().Be(foreign.Name);
        stored.Price.Should().Be(foreign.Price);
        stored.ProductIds.Should().Equal(foreign.ProductIds);
    }

    [Fact]
    public async Task An_anonymous_user_cannot_change_a_bundle()
    {
        var client = Factory.CreateClient();
        var dto = new SaveBundleDto("Sinagoga i kej", 150, [ProductSeed.SecondPaidTour.EntityId, ProductSeed.FreeTour.EntityId]);

        var response = await client.PutAsJsonAsync($"/api/payment/bundles/{BundleSeed.DraftBundleOfExplorer.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_owner_deletes_their_draft_bundle()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var bundleId = BundleSeed.DraftBundleOfExplorer.Id;

        var response = await client.DeleteAsync($"/api/payment/bundles/{bundleId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Any(bundle => bundle.Id == bundleId).Should().BeFalse();
    }

    [Fact]
    public async Task An_owner_cannot_delete_another_owners_bundle()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var bundleId = BundleSeed.DraftBundleOfExplorer.Id;

        var response = await client.DeleteAsync($"/api/payment/bundles/{bundleId}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Any(bundle => bundle.Id == bundleId).Should().BeTrue();
    }

    [Fact]
    public async Task An_anonymous_user_cannot_delete_a_bundle()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/payment/bundles/{BundleSeed.DraftBundleOfExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_owner_publishes_their_draft_bundle_and_it_becomes_a_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var bundle = BundleSeed.DraftBundleOfExplorer;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var productsBefore = arrangeContext.Products.Count();

        var response = await client.PostAsync($"/api/payment/bundles/{bundle.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Single(stored => stored.Id == bundle.Id).Status.Should().Be(BundleStatus.Published);
        assertContext.Products.Count().Should().Be(productsBefore + 1);
        var product = assertContext.Products.Single(stored => stored.EntityId == bundle.Id);
        product.Name.Should().Be(bundle.Name);
        product.OwnerId.Should().Be(bundle.OwnerId);
        product.Price.Should().Be(bundle.Price);
        product.IsArchived.Should().BeFalse();
    }

    [Fact]
    public async Task A_bundle_with_one_product_is_not_published_and_gets_no_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var bundleId = BundleSeed.DraftBundleWithOneProduct.Id;

        var response = await client.PostAsync($"/api/payment/bundles/{bundleId}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Single(stored => stored.Id == bundleId).Status.Should().Be(BundleStatus.Draft);
        assertContext.Products.Any(product => product.EntityId == bundleId).Should().BeFalse();
    }

    [Fact]
    public async Task An_anonymous_user_cannot_publish_a_bundle()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/bundles/{BundleSeed.DraftBundleOfExplorer.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_owner_archives_their_published_bundle_and_its_product_is_archived()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var bundleId = BundleSeed.PublishedBundleOfExplorer.Id;

        var response = await client.PostAsync($"/api/payment/bundles/{bundleId}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Single(stored => stored.Id == bundleId).Status.Should().Be(BundleStatus.Archived);
        assertContext.Products.Single(product => product.EntityId == bundleId).IsArchived.Should().BeTrue();
    }

    [Fact]
    public async Task A_draft_bundle_is_not_archived_and_stays_a_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var bundleId = BundleSeed.DraftBundleOfExplorer.Id;

        var response = await client.PostAsync($"/api/payment/bundles/{bundleId}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Bundles.Single(stored => stored.Id == bundleId).Status.Should().Be(BundleStatus.Draft);
    }

    [Fact]
    public async Task An_anonymous_user_cannot_archive_a_bundle()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/bundles/{BundleSeed.PublishedBundleOfExplorer.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}

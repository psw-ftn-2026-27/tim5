using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Bundling;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Bundling;

public class BundlingQueryTests : BaseIntegrationTest
{
    public BundlingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task An_owner_sees_only_their_products_that_are_not_archived_as_bundleable()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = ProductSeed.All
            .Where(product => product.OwnerId == WellKnownUsers.Explorer && !product.IsArchived)
            .Select(product => product.EntityId);

        var result = await client.GetFromJsonAsync<List<BundleableProductDto>>("/api/payment/bundles/products", JsonOptions);

        result!.Select(product => product.ProductId).Should().BeEquivalentTo(expectedIds);
    }
}

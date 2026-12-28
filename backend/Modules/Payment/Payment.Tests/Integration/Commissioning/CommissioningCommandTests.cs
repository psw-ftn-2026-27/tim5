using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Commissioning;
using Payment.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Commissioning;

public class CommissioningCommandTests : BaseIntegrationTest
{
    public CommissioningCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_changing_the_commission_for_the_first_time_stores_the_new_commission_with_the_moment_it_takes_effect()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var commissionCountBefore = arrangeContext.PlatformCommissions.Count();
        var before = DateTime.UtcNow;

        var response = await client.PutAsJsonAsync("/api/payment/commission", new ChangeCommissionDto(15));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.PlatformCommissions.Count().Should().Be(commissionCountBefore + 1);
        var stored = assertContext.PlatformCommissions.Single();
        stored.Rate.Value.Should().Be(15);
        stored.EffectiveFrom.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public async Task Administrator_cannot_set_a_commission_of_fifty_one_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var commissionCountBefore = arrangeContext.PlatformCommissions.Count();

        var response = await client.PutAsJsonAsync("/api/payment/commission", new ChangeCommissionDto(51));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.PlatformCommissions.Count().Should().Be(commissionCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_the_commission()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/payment/commission", new ChangeCommissionDto(15));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Tourist_cannot_change_the_commission()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync("/api/payment/commission", new ChangeCommissionDto(15));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

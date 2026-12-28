using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Commissioning;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Commissioning;

public class CommissioningQueryTests : BaseIntegrationTest
{
    public CommissioningQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Until_a_commission_is_stored_the_administrator_sees_a_commission_of_twenty_without_a_start()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var commission = await client.GetFromJsonAsync<CommissionDto>("/api/payment/commission", JsonOptions);

        commission.Should().Be(new CommissionDto(20, null));
    }
}

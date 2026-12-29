using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.PayoutReviewing;
using Payment.Domain.EarningsStatements;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.PayoutReviewing;

public class PayoutReviewingQueryTests : BaseIntegrationTest
{
    public PayoutReviewingQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_sees_only_the_requests_that_wait_for_a_decision()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var pending = await client.GetFromJsonAsync<List<PendingPayoutDto>>("/api/payment/payouts", JsonOptions);

        pending!.Select(item => item.StatementId).Should().BeEquivalentTo(
            EarningsStatementSeed.All
                .Where(statement => statement.Status == EarningsStatementStatus.Requested)
                .Select(statement => statement.Id));
    }
}

using System.Net;
using FluentAssertions;
using Payment.Domain.EarningsStatements;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.EarningsTracking;

public class EarningsTrackingCommandTests : BaseIntegrationTest
{
    public EarningsTrackingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_requests_a_payout_and_the_statement_becomes_requested()
    {
        var statement = EarningsStatementSeed.CalculatedNovemberStatementOfExplorer;
        var client = Factory.CreateClientFor(statement.AuthorId, "explorer");

        var response = await client.PostAsync($"/api/payment/earnings/{statement.Id}/payout-request", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.EarningsStatements.Single(item => item.Id == statement.Id).Status
            .Should().Be(EarningsStatementStatus.Requested);
    }

    [Fact]
    public async Task An_already_requested_statement_cannot_be_requested_again_and_stays_unchanged()
    {
        var statement = EarningsStatementSeed.RequestedOctoberStatementOfExplorer;
        var client = Factory.CreateClientFor(statement.AuthorId, "explorer");

        var response = await client.PostAsync($"/api/payment/earnings/{statement.Id}/payout-request", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.EarningsStatements.Single(item => item.Id == statement.Id);
        stored.Status.Should().Be(EarningsStatementStatus.Requested);
        stored.Total.Should().Be(statement.Total);
    }

    [Fact]
    public async Task Requesting_a_payout_for_a_statement_that_does_not_exist_is_rejected_and_changes_no_statement()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var requestedCount = arrangeContext.EarningsStatements.Count(item => item.Status == EarningsStatementStatus.Requested);

        var response = await client.PostAsync($"/api/payment/earnings/{Guid.NewGuid()}/payout-request", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.EarningsStatements.Count(item => item.Status == EarningsStatementStatus.Requested).Should().Be(requestedCount);
    }

    [Fact]
    public async Task Anonymous_user_cannot_request_a_payout()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/payment/earnings/{EarningsStatementSeed.CalculatedNovemberStatementOfExplorer.Id}/payout-request", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_request_a_payout()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/payment/earnings/{EarningsStatementSeed.CalculatedNovemberStatementOfExplorer.Id}/payout-request", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

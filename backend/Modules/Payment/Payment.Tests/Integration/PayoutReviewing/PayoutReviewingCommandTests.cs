using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Payment.Application.PayoutReviewing;
using Payment.Domain.EarningsStatements;
using Payment.Domain.Wallets;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.PayoutReviewing;

public class PayoutReviewingCommandTests : BaseIntegrationTest
{
    public PayoutReviewingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_approves_the_request_of_an_author_without_a_wallet_and_the_author_gets_a_wallet_with_the_payout()
    {
        var statement = EarningsStatementSeed.RequestedOctoberStatementOfSecondExplorer;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/payouts/{statement.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.EarningsStatements.Single(item => item.Id == statement.Id);
        stored.Status.Should().Be(EarningsStatementStatus.Paid);
        stored.PaidAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        var wallet = assertContext.Wallets.Single(item => item.TouristId == statement.AuthorId);
        wallet.Balance.Should().Be(statement.Total);
        wallet.Transactions.Should().ContainSingle(transaction =>
            transaction.Type == TransactionType.Payout
            && transaction.StatementId == statement.Id
            && transaction.Amount.Value == statement.Total
            && transaction.AdministratorId == WellKnownUsers.Administrator);
    }

    [Fact]
    public async Task An_already_paid_statement_cannot_be_approved_again_and_nothing_is_paid_into_the_wallet()
    {
        var statement = EarningsStatementSeed.PaidSeptemberStatementOfPaidAuthor;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var walletBefore = arrangeContext.Wallets.AsNoTracking().Single(item => item.TouristId == statement.AuthorId);
        var balanceBefore = walletBefore.Balance;
        var transactionCountBefore = walletBefore.Transactions.Count;

        var response = await client.PostAsync($"/api/payment/payouts/{statement.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var wallet = assertContext.Wallets.Single(item => item.TouristId == statement.AuthorId);
        wallet.Balance.Should().Be(balanceBefore);
        wallet.Transactions.Should().HaveCount(transactionCountBefore);
        assertContext.EarningsStatements.Single(item => item.Id == statement.Id).Status
            .Should().Be(EarningsStatementStatus.Paid);
    }

    [Fact]
    public async Task Administrator_rejects_a_request_with_a_reason_and_the_statement_keeps_the_reason()
    {
        var statement = EarningsStatementSeed.RequestedOctoberStatementOfExplorer;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/payment/payouts/{statement.Id}/rejection", new RejectPayoutDto("Bank details are missing."));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.EarningsStatements.Single(item => item.Id == statement.Id);
        stored.Status.Should().Be(EarningsStatementStatus.Rejected);
        stored.RejectionReason.Should().Be("Bank details are missing.");
    }

    [Fact]
    public async Task Approving_a_statement_that_does_not_exist_is_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/payouts/{Guid.NewGuid()}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Rejecting_a_statement_that_does_not_exist_is_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/payment/payouts/{Guid.NewGuid()}/rejection", new RejectPayoutDto("Bank details are missing."));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_approve_a_payout()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/payment/payouts/{EarningsStatementSeed.RequestedOctoberStatementOfSecondExplorer.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_approve_a_payout()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PostAsync(
            $"/api/payment/payouts/{EarningsStatementSeed.RequestedOctoberStatementOfSecondExplorer.Id}/approval", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_reject_a_payout()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/payment/payouts/{EarningsStatementSeed.RequestedOctoberStatementOfExplorer.Id}/rejection",
            new RejectPayoutDto("Bank details are missing."));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_reject_a_payout()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync(
            $"/api/payment/payouts/{EarningsStatementSeed.RequestedOctoberStatementOfExplorer.Id}/rejection",
            new RejectPayoutDto("Bank details are missing."));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using FluentAssertions;
using Payment.Domain.EarningEntries;
using Payment.Domain.EarningsStatements;
using Payment.Domain.PlatformCommissions;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.EarningsStatements;

public class PayoutApproverTests
{
    private static readonly Guid AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000002");

    private static readonly DateTime Now = new(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Approval_pays_exactly_the_statement_total_into_the_wallet_as_a_payout_of_that_statement()
    {
        var statement = CreateStatement();
        statement.RequestPayout(AuthorId);
        var wallet = new Wallet(AuthorId);

        new PayoutApprover().Approve(statement, wallet, WellKnownUsers.Administrator, Now);

        wallet.Balance.Should().Be(statement.Total);
        var payout = wallet.Transactions.Should().ContainSingle().Subject;
        payout.Type.Should().Be(TransactionType.Payout);
        payout.Amount.Value.Should().Be(statement.Total);
        payout.StatementId.Should().Be(statement.Id);
    }

    [Fact]
    public void A_failed_approval_pays_nothing_into_the_wallet()
    {
        var statement = CreateStatement();
        var wallet = new Wallet(AuthorId);

        var approve = () => new PayoutApprover().Approve(statement, wallet, WellKnownUsers.Administrator, Now);

        approve.Should().Throw<DomainException>();
        wallet.Balance.Should().Be(0);
        wallet.Transactions.Should().BeEmpty();
    }

    private static EarningsStatement CreateStatement()
    {
        var first = new EarningEntry(
            Guid.NewGuid(), Guid.NewGuid(), AuthorId, 150, 150, 150, null, null, null,
            new CommissionPercentage(20), new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc));
        var second = new EarningEntry(
            Guid.NewGuid(), Guid.NewGuid(), AuthorId, 200, 200, 200, null, null, null,
            new CommissionPercentage(20), new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc));
        return new EarningsStatement(AuthorId, new Period(2026, 11), [first, second]);
    }
}

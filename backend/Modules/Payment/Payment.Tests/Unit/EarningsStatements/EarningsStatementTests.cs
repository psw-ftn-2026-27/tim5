using FluentAssertions;
using Payment.Domain.EarningEntries;
using Payment.Domain.EarningsStatements;
using Payment.Domain.PlatformCommissions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.EarningsStatements;

public class EarningsStatementTests
{
    private static readonly Guid AuthorId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    private static readonly DateTime Now = new(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void A_payout_can_be_requested_for_a_calculated_statement()
    {
        var statement = CreateStatement(100);

        statement.RequestPayout(AuthorId);

        statement.Status.Should().Be(EarningsStatementStatus.Requested);
    }

    [Fact]
    public void A_payout_cannot_be_requested_for_a_requested_statement()
    {
        var statement = CreateStatement(100);
        statement.RequestPayout(AuthorId);

        var request = () => statement.RequestPayout(AuthorId);

        request.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_payout_cannot_be_requested_for_a_statement_of_zero()
    {
        var statement = CreateStatement(0);

        var request = () => statement.RequestPayout(AuthorId);

        request.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_author_cannot_request_a_payout_for_a_statement_that_is_not_theirs()
    {
        var statement = CreateStatement(100);

        var request = () => statement.RequestPayout(Guid.NewGuid());

        request.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void A_payout_can_be_requested_again_for_a_rejected_statement()
    {
        var statement = CreateStatementIn(EarningsStatementStatus.Rejected);

        statement.RequestPayout(AuthorId);

        statement.Status.Should().Be(EarningsStatementStatus.Requested);
    }

    [Fact]
    public void A_payout_cannot_be_requested_for_a_paid_statement()
    {
        var statement = CreateStatementIn(EarningsStatementStatus.Paid);

        var request = () => statement.RequestPayout(AuthorId);

        request.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_approved_statement_becomes_paid_with_the_approval_time()
    {
        var statement = CreateStatementIn(EarningsStatementStatus.Requested);

        statement.ApprovePayout(Now);

        statement.Status.Should().Be(EarningsStatementStatus.Paid);
        statement.PaidAt.Should().Be(Now);
    }

    [Theory]
    [InlineData(EarningsStatementStatus.Calculated)]
    [InlineData(EarningsStatementStatus.Paid)]
    [InlineData(EarningsStatementStatus.Rejected)]
    public void A_statement_that_is_not_requested_cannot_be_approved(EarningsStatementStatus status)
    {
        var statement = CreateStatementIn(status);

        var approve = () => statement.ApprovePayout(Now);

        approve.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(EarningsStatementStatus.Calculated)]
    [InlineData(EarningsStatementStatus.Paid)]
    [InlineData(EarningsStatementStatus.Rejected)]
    public void A_statement_that_is_not_requested_cannot_be_rejected(EarningsStatementStatus status)
    {
        var statement = CreateStatementIn(status);

        var reject = () => statement.RejectPayout("Bank details are missing.");

        reject.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void A_payout_cannot_be_rejected_without_a_reason(string? reason)
    {
        var statement = CreateStatementIn(EarningsStatementStatus.Requested);

        var reject = () => statement.RejectPayout(reason!);

        reject.Should().Throw<DomainException>();
    }

    private static EarningsStatement CreateStatementIn(EarningsStatementStatus status)
    {
        var statement = CreateStatement(100);
        if (status == EarningsStatementStatus.Calculated)
        {
            return statement;
        }

        statement.RequestPayout(AuthorId);
        if (status == EarningsStatementStatus.Paid)
        {
            statement.ApprovePayout(Now);
        }

        if (status == EarningsStatementStatus.Rejected)
        {
            statement.RejectPayout("Bank details are missing.");
        }

        return statement;
    }

    private static EarningsStatement CreateStatement(int paidPrice)
    {
        var entry = new EarningEntry(
            Guid.NewGuid(), Guid.NewGuid(), AuthorId, paidPrice, paidPrice, paidPrice, null, null, null,
            new CommissionPercentage(20), new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc));
        return new EarningsStatement(AuthorId, new Period(2026, 11), [entry]);
    }
}

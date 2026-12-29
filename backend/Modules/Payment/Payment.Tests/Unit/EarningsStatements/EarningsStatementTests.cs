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

    private static EarningsStatement CreateStatement(int paidPrice)
    {
        var entry = new EarningEntry(
            Guid.NewGuid(), Guid.NewGuid(), AuthorId, paidPrice, paidPrice, paidPrice, null, null, null,
            new CommissionPercentage(20), new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc));
        return new EarningsStatement(AuthorId, new Period(2026, 11), [entry]);
    }
}

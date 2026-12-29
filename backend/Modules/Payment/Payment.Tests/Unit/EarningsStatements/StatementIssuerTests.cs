using FluentAssertions;
using Payment.Domain.EarningEntries;
using Payment.Domain.EarningsStatements;
using Payment.Domain.PlatformCommissions;
using Xunit;

namespace Payment.Tests.Unit.EarningsStatements;

public class StatementIssuerTests
{
    private static readonly Guid FirstAuthorId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly Guid SecondAuthorId = Guid.Parse("00000000-0000-0000-0000-000000000002");
    private static readonly Period November = new(2026, 11);

    [Fact]
    public void Two_authors_get_two_statements_each_totalling_the_author_shares_of_their_own_entries()
    {
        var entries = new List<EarningEntry>
        {
            CreateEntry(FirstAuthorId, 100),
            CreateEntry(FirstAuthorId, 50),
            CreateEntry(SecondAuthorId, 200)
        };

        var statements = new StatementIssuer().Issue(November, entries, []);

        statements.Select(statement => (statement.AuthorId, statement.Total))
            .Should().BeEquivalentTo([(FirstAuthorId, 80 + 40), (SecondAuthorId, 160)]);
    }

    [Fact]
    public void An_author_who_already_has_a_statement_for_the_month_gets_no_new_one()
    {
        var existingStatement = new EarningsStatement(FirstAuthorId, November, [CreateEntry(FirstAuthorId, 100)]);
        var entries = new List<EarningEntry> { CreateEntry(FirstAuthorId, 50), CreateEntry(SecondAuthorId, 200) };

        var statements = new StatementIssuer().Issue(November, entries, [existingStatement]);

        statements.Select(statement => statement.AuthorId).Should().BeEquivalentTo([SecondAuthorId]);
    }

    private static EarningEntry CreateEntry(Guid authorId, int paidPrice)
    {
        return new EarningEntry(
            Guid.NewGuid(), Guid.NewGuid(), authorId, paidPrice, paidPrice, paidPrice, null, null, null,
            new CommissionPercentage(20), new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc));
    }
}

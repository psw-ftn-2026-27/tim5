using Payment.Domain.EarningEntries;

namespace Payment.Domain.EarningsStatements;

public sealed class StatementIssuer
{
    // One statement for every author with entries in the period who does not have a statement for it yet.
    public IReadOnlyList<EarningsStatement> Issue(
        Period period,
        IReadOnlyList<EarningEntry> entries,
        IReadOnlyList<EarningsStatement> existingStatements)
    {
        var authorsWithStatement = existingStatements
            .Where(statement => statement.Period == period)
            .Select(statement => statement.AuthorId)
            .ToHashSet();

        return entries
            .Where(entry => !authorsWithStatement.Contains(entry.AuthorId))
            .GroupBy(entry => entry.AuthorId)
            .Select(group => new EarningsStatement(group.Key, period, group.ToList()))
            .ToList();
    }
}

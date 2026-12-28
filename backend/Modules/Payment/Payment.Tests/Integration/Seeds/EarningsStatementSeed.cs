using Payment.Domain.EarningsStatements;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class EarningsStatementSeed
{
    public static readonly EarningsStatement RequestedOctoberStatementOfExplorer = new(
        WellKnownUsers.Explorer, new Period(2026, 10), [EarningEntrySeed.OctoberEntryOfExplorer]);

    public static readonly EarningsStatement CalculatedNovemberStatementOfExplorer = new(
        WellKnownUsers.Explorer, new Period(2026, 11), [EarningEntrySeed.NovemberEntryOfExplorer]);

    public static readonly EarningsStatement CalculatedNovemberStatementOfSecondExplorer = new(
        WellKnownUsers.SecondExplorer, new Period(2026, 11), [EarningEntrySeed.NovemberEntryOfSecondExplorer]);

    static EarningsStatementSeed()
    {
        RequestedOctoberStatementOfExplorer.RequestPayout(WellKnownUsers.Explorer);
    }

    public static EarningsStatement[] All =>
        [RequestedOctoberStatementOfExplorer, CalculatedNovemberStatementOfExplorer, CalculatedNovemberStatementOfSecondExplorer];
}

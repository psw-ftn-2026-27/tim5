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

    public static readonly EarningsStatement RequestedOctoberStatementOfSecondExplorer = new(
        WellKnownUsers.SecondExplorer, new Period(2026, 10), [EarningEntrySeed.OctoberEntryOfSecondExplorer]);

    public static readonly EarningsStatement PaidSeptemberStatementOfPaidAuthor = new(
        EarningEntrySeed.PaidAuthorId, new Period(2026, 9), [EarningEntrySeed.SeptemberEntryOfPaidAuthor]);

    static EarningsStatementSeed()
    {
        RequestedOctoberStatementOfExplorer.RequestPayout(WellKnownUsers.Explorer);
        RequestedOctoberStatementOfSecondExplorer.RequestPayout(WellKnownUsers.SecondExplorer);
        PaidSeptemberStatementOfPaidAuthor.RequestPayout(EarningEntrySeed.PaidAuthorId);
        PaidSeptemberStatementOfPaidAuthor.ApprovePayout(new DateTime(2026, 10, 2, 9, 0, 0, DateTimeKind.Utc));
    }

    public static EarningsStatement[] All =>
        [RequestedOctoberStatementOfExplorer, CalculatedNovemberStatementOfExplorer, CalculatedNovemberStatementOfSecondExplorer,
            RequestedOctoberStatementOfSecondExplorer, PaidSeptemberStatementOfPaidAuthor];
}

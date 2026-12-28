using Payment.Domain.EarningEntries;
using Payment.Domain.PlatformCommissions;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class EarningEntrySeed
{
    public static readonly EarningEntry OctoberEntryOfExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000001"),
        ProductSeed.SecondPaidTour.EntityId,
        WellKnownUsers.Explorer,
        200,
        200,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 10, 12, 10, 0, 0, DateTimeKind.Utc));

    public static readonly EarningEntry NovemberEntryOfExplorer = new(
        PurchaseSeed.PurchaseOfExplorer.Id,
        ProductSeed.PaidTour.EntityId,
        WellKnownUsers.Explorer,
        150,
        150,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 11, 16, 10, 0, 0, DateTimeKind.Utc));

    public static readonly EarningEntry NovemberEntryOfSecondExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000002"),
        ProductSeed.OtherOwnersTour.EntityId,
        WellKnownUsers.SecondExplorer,
        180,
        180,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));

    public static EarningEntry[] All => [OctoberEntryOfExplorer, NovemberEntryOfExplorer, NovemberEntryOfSecondExplorer];
}

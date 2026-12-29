using Payment.Domain.EarningEntries;
using Payment.Domain.PlatformCommissions;
using Shared.Tests;

namespace Payment.Tests.Integration.Seeds;

internal static class EarningEntrySeed
{
    public static readonly Guid PaidAuthorId = Guid.Parse("00000000-0000-0000-0002-000000000015");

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

    public static readonly EarningEntry OctoberEntryOfSecondExplorer = new(
        Guid.Parse("00000000-0000-0000-0007-000000000003"),
        ProductSeed.OtherOwnersTour.EntityId,
        WellKnownUsers.SecondExplorer,
        250,
        250,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc));

    public static readonly EarningEntry SeptemberEntryOfPaidAuthor = new(
        Guid.Parse("00000000-0000-0000-0007-000000000004"),
        ProductSeed.PaidTour.EntityId,
        PaidAuthorId,
        100,
        100,
        null,
        null,
        null,
        new CommissionPercentage(20),
        new DateTime(2026, 9, 15, 10, 0, 0, DateTimeKind.Utc));

    public static EarningEntry[] All =>
        [OctoberEntryOfExplorer, NovemberEntryOfExplorer, NovemberEntryOfSecondExplorer, OctoberEntryOfSecondExplorer, SeptemberEntryOfPaidAuthor];
}

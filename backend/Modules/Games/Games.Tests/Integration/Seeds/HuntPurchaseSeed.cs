using Payment.Domain.PurchaseTokens;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

// Payment's records of bought treasure hunts.
internal static class HuntPurchaseSeed
{
    public static readonly PurchaseToken CityCenterHuntBoughtBySecondExplorer = new(
        WellKnownUsers.SecondExplorer,
        TreasureHuntSeed.PublishedCityCenterHunt.Id,
        new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken CityCenterHuntBoughtByPlayerWithAStartedAttempt = new(
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.UserId,
        TreasureHuntSeed.PublishedCityCenterHunt.Id,
        new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken CityCenterHuntBoughtByPlayerWithAnAttemptPastItsDeadline = new(
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttemptPastItsDeadline.UserId,
        TreasureHuntSeed.PublishedCityCenterHunt.Id,
        new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

    public static PurchaseToken[] All =>
    [
        CityCenterHuntBoughtBySecondExplorer,
        CityCenterHuntBoughtByPlayerWithAStartedAttempt,
        CityCenterHuntBoughtByPlayerWithAnAttemptPastItsDeadline
    ];
}

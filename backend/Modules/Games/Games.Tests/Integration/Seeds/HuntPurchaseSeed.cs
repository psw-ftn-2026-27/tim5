using Payment.Domain.TourPurchaseTokens;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

// Payment's records of bought treasure hunts.
internal static class HuntPurchaseSeed
{
    public static readonly TourPurchaseToken CityCenterHuntBoughtBySecondExplorer = new(
        WellKnownUsers.SecondExplorer,
        TreasureHuntSeed.PublishedCityCenterHunt.Id,
        new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

    public static readonly TourPurchaseToken CityCenterHuntBoughtByPlayerWithAStartedAttempt = new(
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.UserId,
        TreasureHuntSeed.PublishedCityCenterHunt.Id,
        new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

    public static readonly TourPurchaseToken CityCenterHuntBoughtByPlayerWithAnAttemptPastItsDeadline = new(
        TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttemptPastItsDeadline.UserId,
        TreasureHuntSeed.PublishedCityCenterHunt.Id,
        new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc));

    public static TourPurchaseToken[] All =>
    [
        CityCenterHuntBoughtBySecondExplorer,
        CityCenterHuntBoughtByPlayerWithAStartedAttempt,
        CityCenterHuntBoughtByPlayerWithAnAttemptPastItsDeadline
    ];
}

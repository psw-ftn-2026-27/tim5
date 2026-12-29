using Payment.Domain.PurchaseTokens;

namespace Exploration.Tests.Integration.Seeds;

// Payment's purchase tokens, so starting and previewing a tour get real answers through IPaymentApi.
// Named TourPurchaseSeed, not PurchaseTokenSeed, because Payment.Tests sees this namespace next to its own seeds.
internal static class TourPurchaseSeed
{
    public static readonly PurchaseToken OldTownBoughtByBuyerWithPosition = new(
        TouristPositionSeed.OldTownBuyerAtLibertySquare.UserId,
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken ArchivedSalasiBoughtByBuyerWithPosition = new(
        TouristPositionSeed.OldTownBuyerAtLibertySquare.UserId,
        TourSeed.ArchivedSalasi.Id,
        new DateTime(2026, 11, 15, 10, 5, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OldTownBoughtByBuyerWithoutPosition = new(
        Guid.Parse("00000000-0000-0000-0008-000000000002"),
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 11, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OldTownBoughtByTouristOnOldTown = new(
        TouristPositionSeed.TouristOnOldTownAtDanubePark.UserId,
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken FortressBoughtByTouristOnFortress = new(
        TouristPositionSeed.TouristOnFortressAtGalleries.UserId,
        TourSeed.PublishedFortressWithSecrets.Id,
        new DateTime(2026, 11, 16, 12, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken FortressBoughtByBuyerWhoAbandoned = new(
        TouristPositionSeed.FortressBuyerWhoAbandonedAtGalleries.UserId,
        TourSeed.PublishedFortressWithSecrets.Id,
        new DateTime(2026, 11, 16, 12, 5, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OldTownBoughtByReviewerWithoutReview = new(
        Guid.Parse("00000000-0000-0000-0008-000000000006"),
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 13, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OldTownBoughtByReviewerWithReview = new(
        Guid.Parse("00000000-0000-0000-0008-000000000007"),
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 14, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OldTownBoughtByOldTownAbandoner = new(
        TouristPositionSeed.OldTownAbandonerAtLibertySquare.UserId,
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 15, 0, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OldTownBoughtByOldTownAbandonerWithoutPosition = new(
        Guid.Parse("00000000-0000-0000-0008-000000000012"),
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 15, 5, 0, DateTimeKind.Utc));

    public static readonly PurchaseToken OldTownBoughtByLongAgoOldTownAbandoner = new(
        TouristPositionSeed.LongAgoOldTownAbandonerAtLibertySquare.UserId,
        TourSeed.PublishedOldTown.Id,
        new DateTime(2026, 11, 15, 15, 10, 0, DateTimeKind.Utc));

    public static PurchaseToken[] All =>
        [OldTownBoughtByBuyerWithPosition, ArchivedSalasiBoughtByBuyerWithPosition,
            OldTownBoughtByBuyerWithoutPosition, OldTownBoughtByTouristOnOldTown,
            FortressBoughtByTouristOnFortress, FortressBoughtByBuyerWhoAbandoned,
            OldTownBoughtByReviewerWithoutReview, OldTownBoughtByReviewerWithReview,
            OldTownBoughtByOldTownAbandoner, OldTownBoughtByOldTownAbandonerWithoutPosition,
            OldTownBoughtByLongAgoOldTownAbandoner];
}

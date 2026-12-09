using Exploration.Domain.TourReviews;

namespace Exploration.Tests.Integration.Seeds;

internal static class TourReviewSeed
{
    public static readonly TourReview OldTownReviewedByReviewerWithReview = new(
        TourSeed.PublishedOldTown.Id,
        TourPurchaseSeed.OldTownBoughtByReviewerWithReview.TouristId,
        new Rating(3),
        "Lepa šetnja, ali prekratka.",
        [UploadedImageSeed.ReviewerWithReviewsLinkedPortaPhoto.Id],
        50m,
        new DateTime(2026, 11, 16, 18, 0, 0, DateTimeKind.Utc));

    public static TourReview[] All => [OldTownReviewedByReviewerWithReview];
}

namespace Exploration.Tests.Integration.Seeds;

internal static class ExplorationSeed
{
    public static object[] All => [.. TourSeed.All, .. UploadedImageSeed.All, .. TouristPositionSeed.All, .. TourExecutionSeed.All, .. TourReviewSeed.All, .. LocationSearchSeed.All];
}

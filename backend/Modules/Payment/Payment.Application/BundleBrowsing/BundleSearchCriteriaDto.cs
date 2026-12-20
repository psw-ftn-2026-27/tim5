namespace Payment.Application.BundleBrowsing;

// The area is given with all three of Latitude, Longitude and RadiusKm, or with none of them.
public sealed record BundleSearchCriteriaDto(
    string? Name,
    double? Latitude,
    double? Longitude,
    double? RadiusKm,
    BundleSortOrder Sort = BundleSortOrder.PriceAscending);

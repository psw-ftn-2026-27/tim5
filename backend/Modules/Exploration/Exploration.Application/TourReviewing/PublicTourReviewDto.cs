using Exploration.Application.UploadedImages;

namespace Exploration.Application.TourReviewing;

// A review as any tourist sees it on the tour's page. The username comes from Identity, so the
// read repository leaves it empty and TourReviewingQueries fills it in.
public sealed record PublicTourReviewDto(
    Guid Id,
    Guid TouristId,
    string? TouristUsername,
    int Rating,
    string Comment,
    List<UploadedImageDto> Images,
    DateTime CreatedAt,
    DateTime? LastModifiedAt,
    decimal CompletionPercentage);

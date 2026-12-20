using Exploration.Application.UploadedImages;

namespace Exploration.Application.TourReviewing;

public sealed record TourReviewDto(
    Guid Id,
    int Rating,
    string Comment,
    List<UploadedImageDto> Images,
    DateTime CreatedAt,
    decimal CompletionPercentage,
    DateTime? LastModifiedAt);

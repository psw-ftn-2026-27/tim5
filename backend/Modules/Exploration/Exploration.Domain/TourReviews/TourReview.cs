using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Domain.TourReviews;

public sealed class TourReview : AggregateRoot
{
    public Guid TourId { get; private set; }
    public Guid TouristId { get; private set; }
    public Rating Rating { get; private set; }
    public string Comment { get; private set; }
    public List<Guid> ImageIds { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public decimal CompletionPercentage { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }

    private TourReview()
    {
        Rating = null!;
        Comment = null!;
        ImageIds = null!;
    }

    // Created through TourReviewer, which checks the rules spanning the purchase, the tour and the executions.
    public TourReview(Guid tourId, Guid touristId, Rating rating, string comment, List<Guid> imageIds, decimal completionPercentage, DateTime createdAt)
        : base(Guid.NewGuid())
    {
        Rating = null!;
        Comment = null!;
        ImageIds = null!;
        SetContent(rating, comment, imageIds);

        TourId = tourId;
        TouristId = touristId;
        CreatedAt = createdAt;
        CompletionPercentage = completionPercentage;
    }

    // Changed through TourReviewer; the creation time and the completion percentage stay as they were.
    public void Change(Rating rating, string comment, List<Guid> imageIds, DateTime at)
    {
        SetContent(rating, comment, imageIds);
        LastModifiedAt = at;
    }

    private void SetContent(Rating rating, string comment, List<Guid> imageIds)
    {
        if (rating is null)
        {
            throw new DomainException("A review requires a rating.");
        }
        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new DomainException("A review requires a comment.");
        }
        if (imageIds is null)
        {
            throw new DomainException("A review requires a list of images, even an empty one.");
        }

        Rating = rating;
        Comment = comment;
        ImageIds = imageIds;
    }
}

using Exploration.Domain.TourReviews;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Unit.TourReviews;

public class TourReviewTests
{
    private static readonly DateTime CreatedAt = new(2026, 11, 20, 9, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime ChangedAt = new(2026, 11, 21, 9, 0, 0, DateTimeKind.Utc);

    private static TourReview CreateReview() =>
        new(Guid.NewGuid(), WellKnownUsers.SecondExplorer, new Rating(3), "Lepa tura.", [Guid.NewGuid()], 50m, CreatedAt);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Review_without_a_comment_is_rejected(string comment)
    {
        var creation = () => new TourReview(Guid.NewGuid(), WellKnownUsers.SecondExplorer, new Rating(3), comment, [], 50m, CreatedAt);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Changed_review_gets_the_new_rating_comment_and_images_with_its_change_time_and_keeps_its_creation_time_and_completion()
    {
        var review = CreateReview();
        var newImageId = Guid.NewGuid();

        review.Change(new Rating(5), "Još lepša tura.", [newImageId], ChangedAt);

        review.Rating.Should().Be(new Rating(5));
        review.Comment.Should().Be("Još lepša tura.");
        review.ImageIds.Should().Equal(newImageId);
        review.LastModifiedAt.Should().Be(ChangedAt);
        review.CreatedAt.Should().Be(CreatedAt);
        review.CompletionPercentage.Should().Be(50m);
    }
}

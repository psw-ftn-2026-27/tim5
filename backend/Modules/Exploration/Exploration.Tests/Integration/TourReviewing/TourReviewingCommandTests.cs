using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourReviewing;
using Exploration.Domain.TourReviews;
using Exploration.Infrastructure.Persistence;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourReviewing;

public class TourReviewingCommandTests : BaseIntegrationTest
{
    public TourReviewingCommandTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_who_meets_the_conditions_writes_a_review_stored_with_its_rating_comment_and_completion_and_its_images_linked()
    {
        var touristId = TourPurchaseSeed.OldTownBoughtByReviewerWithoutReview.TouristId;
        var client = Factory.CreateClientFor(touristId, "explorer");
        List<Guid> imageIds =
        [
            UploadedImageSeed.ReviewerWithoutReviewsUnlinkedFountainPhoto.Id,
            UploadedImageSeed.ReviewerWithoutReviewsUnlinkedParkPhoto.Id
        ];
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.TourReviews.Count();

        var response = await client.PostAsJsonAsync($"/api/exploration/tours/{TourSeed.PublishedOldTown.Id}/reviews",
            new WriteReviewDto(5, "Odlična tura kroz stari grad.", imageIds));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.TourReviews.Count().Should().Be(reviewCountBefore + 1);
        var stored = assertContext.TourReviews.Single(review =>
            review.TourId == TourSeed.PublishedOldTown.Id && review.TouristId == touristId);
        stored.Rating.Should().Be(new Rating(5));
        stored.Comment.Should().Be("Odlična tura kroz stari grad.");
        stored.ImageIds.Should().BeEquivalentTo(imageIds);
        stored.CompletionPercentage.Should().Be(TourExecutionSeed.RecentHalfOfOldTownOfReviewerWithoutReview.CompletionPercentage);
        stored.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        assertContext.UploadedImages.Where(image => imageIds.Contains(image.Id))
            .Should().OnlyContain(image => image.IsLinked);
    }

    [Fact]
    public async Task Review_of_a_tourist_who_does_not_meet_the_conditions_is_rejected_and_nothing_is_stored()
    {
        var touristId = TourPurchaseSeed.FortressBoughtByBuyerWhoAbandoned.TouristId;
        var client = Factory.CreateClientFor(touristId, "explorer");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.TourReviews.Count();

        var response = await client.PostAsJsonAsync($"/api/exploration/tours/{TourSeed.PublishedFortressWithSecrets.Id}/reviews",
            new WriteReviewDto(4, "Galerije su sjajne.", []));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.TourReviews.Count().Should().Be(reviewCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_write_a_review()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/exploration/tours/{TourSeed.PublishedOldTown.Id}/reviews",
            new WriteReviewDto(5, "Odlična tura.", []));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_write_a_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/exploration/tours/{TourSeed.PublishedOldTown.Id}/reviews",
            new WriteReviewDto(5, "Odlična tura.", []));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Tourist_changes_their_review_and_the_change_is_stored_with_its_new_image_linked()
    {
        var seeded = TourReviewSeed.OldTownReviewedByReviewerWithReview;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");
        List<Guid> imageIds =
        [
            UploadedImageSeed.ReviewerWithReviewsLinkedPortaPhoto.Id,
            UploadedImageSeed.ReviewerWithReviewsUnlinkedSquarePhoto.Id
        ];

        var response = await client.PutAsJsonAsync($"/api/exploration/tours/{seeded.TourId}/reviews/mine",
            new EditReviewDto(4, "Na drugi pogled, tura je bolja nego što sam mislio.", imageIds));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        var stored = assertContext.TourReviews.Single(review => review.Id == seeded.Id);
        stored.Rating.Should().Be(new Rating(4));
        stored.Comment.Should().Be("Na drugi pogled, tura je bolja nego što sam mislio.");
        stored.ImageIds.Should().BeEquivalentTo(imageIds);
        stored.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        stored.CreatedAt.Should().Be(seeded.CreatedAt);
        stored.CompletionPercentage.Should().Be(seeded.CompletionPercentage);
        assertContext.UploadedImages.Single(image => image.Id == UploadedImageSeed.ReviewerWithReviewsUnlinkedSquarePhoto.Id)
            .IsLinked.Should().BeTrue();
    }

    [Fact]
    public async Task Tourist_without_a_review_cannot_edit_one_and_nothing_is_stored()
    {
        var touristId = TourPurchaseSeed.OldTownBoughtByReviewerWithoutReview.TouristId;
        var client = Factory.CreateClientFor(touristId, "explorer");
        using var arrangeContext = Factory.CreateContext<ExplorationDbContext>();
        var reviewCountBefore = arrangeContext.TourReviews.Count();

        var response = await client.PutAsJsonAsync($"/api/exploration/tours/{TourSeed.PublishedOldTown.Id}/reviews/mine",
            new EditReviewDto(4, "Promenjen utisak.", []));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<ExplorationDbContext>();
        assertContext.TourReviews.Count().Should().Be(reviewCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_edit_a_review()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/exploration/tours/{TourSeed.PublishedOldTown.Id}/reviews/mine",
            new EditReviewDto(4, "Promenjen utisak.", []));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_edit_a_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync($"/api/exploration/tours/{TourSeed.PublishedOldTown.Id}/reviews/mine",
            new EditReviewDto(4, "Promenjen utisak.", []));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

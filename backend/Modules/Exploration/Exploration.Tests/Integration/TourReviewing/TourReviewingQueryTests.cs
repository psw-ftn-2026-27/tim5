using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourReviewing;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Identity.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourReviewing;

public class TourReviewingQueryTests : BaseIntegrationTest
{
    public TourReviewingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_who_has_not_purchased_the_tour_gets_a_refusal_reason_and_has_no_review()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var myReview = await client.GetFromJsonAsync<MyTourReviewDto>(
            $"/api/exploration/tours/{TourSeed.PublishedOldTown.Id}/reviews/mine", JsonOptions);

        myReview!.Review.Should().BeNull();
        myReview.RefusalReason.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Tourist_sees_the_statistics_of_all_reviews_of_a_published_tour_and_its_reviews_newest_first_each_with_its_authors_username()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var seeded = TourReviewSeed.All.Where(review => review.TourId == TourSeed.PublishedMonasteries.Id).ToList();
        var usernames = new Dictionary<Guid, string?>
        {
            [UserSeed.SecondExplorer.Id] = UserSeed.SecondExplorer.UserName,
            [UserSeed.ExplorerWithDeposit.Id] = UserSeed.ExplorerWithDeposit.UserName
        };

        var reviews = await client.GetFromJsonAsync<TourReviewsDto>(
            $"/api/exploration/tours/{TourSeed.PublishedMonasteries.Id}/reviews", JsonOptions);

        reviews!.Statistics.TotalCount.Should().Be(seeded.Count);
        reviews.Statistics.AverageRating.Should().Be(seeded.Average(review => review.Rating.Value));
        reviews.Statistics.RatingCounts.Should().Equal(Enumerable.Range(1, 5)
            .Select(rating => new RatingCountDto(rating, seeded.Count(review => review.Rating.Value == rating))));
        var newestFirst = seeded.OrderByDescending(review => review.CreatedAt).ToList();
        reviews.Reviews.Items.Select(review => review.Id).Should().Equal(newestFirst.Select(review => review.Id));
        reviews.Reviews.Items.Select(review => review.TouristUsername)
            .Should().Equal(newestFirst.Select(review => usernames[review.TouristId]));
    }

    [Fact]
    public async Task Order_by_rating_holds_across_all_reviews_of_the_tour_while_the_statistics_still_cover_all_of_them()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var seeded = TourReviewSeed.All.Where(review => review.TourId == TourSeed.PublishedMonasteries.Id).ToList();
        var topRated = seeded.OrderByDescending(review => review.Rating.Value).ThenByDescending(review => review.CreatedAt).First();

        var reviews = await client.GetFromJsonAsync<TourReviewsDto>(
            $"/api/exploration/tours/{TourSeed.PublishedMonasteries.Id}/reviews?sort=HighestRating&page=1&pageSize=1", JsonOptions);

        reviews!.Reviews.Items.Should().ContainSingle().Which.Id.Should().Be(topRated.Id);
        reviews.Reviews.TotalCount.Should().Be(seeded.Count);
        reviews.Statistics.TotalCount.Should().Be(seeded.Count);
        reviews.Statistics.AverageRating.Should().Be(seeded.Average(review => review.Rating.Value));
    }

    [Fact]
    public async Task Tour_without_reviews_has_no_reviews_no_average_and_a_zero_count_for_every_rating()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var reviews = await client.GetFromJsonAsync<TourReviewsDto>(
            $"/api/exploration/tours/{TourSeed.PublishedVineyards.Id}/reviews", JsonOptions);

        reviews!.Statistics.AverageRating.Should().BeNull();
        reviews.Statistics.TotalCount.Should().Be(0);
        reviews.Statistics.RatingCounts.Should().Equal(Enumerable.Range(1, 5).Select(rating => new RatingCountDto(rating, 0)));
        reviews.Reviews.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Reviews_of_an_archived_tour_are_not_shown_even_to_a_tourist_who_bought_it()
    {
        var client = Factory.CreateClientFor(TourPurchaseSeed.ArchivedSalasiBoughtByBuyerWithPosition.TouristId, "explorer");

        var response = await client.GetAsync($"/api/exploration/tours/{TourSeed.ArchivedSalasi.Id}/reviews");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_reviews_of_a_tour()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tours/{TourSeed.PublishedMonasteries.Id}/reviews");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_the_reviews_of_a_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/tours/{TourSeed.PublishedMonasteries.Id}/reviews");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using System.Net.Http.Json;
using Exploration.Application.TourReviewing;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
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
}

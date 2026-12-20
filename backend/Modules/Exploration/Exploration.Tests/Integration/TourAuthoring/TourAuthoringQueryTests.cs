using System.Net.Http.Json;
using Exploration.Application.TourAuthoring;
using Exploration.Application.UploadedImages;
using Exploration.Domain.TourExecutions;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourAuthoring;

public class TourAuthoringQueryTests : BaseIntegrationTest
{
    public TourAuthoringQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_lists_only_their_own_tours()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var tours = await client.GetFromJsonAsync<List<TourWithIndicatorsDto>>("/api/exploration/tours/mine", JsonOptions);

        tours.Should().HaveCount(TourSeed.All.Count(tour => tour.AuthorId == WellKnownUsers.Explorer));
        tours.Should().OnlyContain(tour => tour.AuthorId == WellKnownUsers.Explorer);
        tours.Should().NotContain(tour => tour.Id == TourSeed.SecondExplorersTrail.Id);
    }

    [Fact]
    public async Task Author_gets_for_a_published_tour_the_count_of_all_its_executions_and_a_completion_percentage_of_only_completed_ones()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TourSeed.PublishedFortressWithSecrets;
        var executions = TourExecutionSeed.All.Where(execution => execution.TourId == seeded.Id).ToList();
        var completed = executions.Count(execution => execution.Status == TourExecutionStatus.Completed);

        var tours = await client.GetFromJsonAsync<List<TourWithIndicatorsDto>>("/api/exploration/tours/mine", JsonOptions);

        var tour = tours!.Single(listed => listed.Id == seeded.Id);
        tour.ExecutionCount.Should().Be(executions.Count);
        tour.CompletionPercentage.Should().BeApproximately(completed * 100.0 / executions.Count, 0.001);
    }

    [Fact]
    public async Task Author_gets_no_executions_and_no_completion_percentage_for_a_published_tour_without_executions()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var tours = await client.GetFromJsonAsync<List<TourWithIndicatorsDto>>("/api/exploration/tours/mine", JsonOptions);

        var tour = tours!.Single(listed => listed.Id == TourSeed.PublishedVineyards.Id);
        tour.ExecutionCount.Should().Be(0);
        tour.CompletionPercentage.Should().BeNull();
    }

    [Fact]
    public async Task Author_gets_with_each_of_their_tours_the_average_of_all_its_ratings_and_none_for_a_published_tour_without_ratings()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var reviewedTourIds = TourReviewSeed.All.Select(review => review.TourId).Distinct().ToList();

        var tours = await client.GetFromJsonAsync<List<TourWithIndicatorsDto>>("/api/exploration/tours/mine", JsonOptions);

        foreach (var tourId in reviewedTourIds)
        {
            var expected = TourReviewSeed.All.Where(review => review.TourId == tourId).Average(review => review.Rating.Value);
            tours!.Single(listed => listed.Id == tourId).AverageRating.Should().BeApproximately(expected, 0.001);
        }
        tours!.Single(listed => listed.Id == TourSeed.PublishedVineyards.Id).AverageRating.Should().BeNull();
    }

    [Fact]
    public async Task Author_gets_no_indicators_for_a_draft_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var tours = await client.GetFromJsonAsync<List<TourWithIndicatorsDto>>("/api/exploration/tours/mine", JsonOptions);

        var tour = tours!.Single(listed => listed.Id == TourSeed.FortressWalk.Id);
        tour.ExecutionCount.Should().BeNull();
        tour.CompletionPercentage.Should().BeNull();
    }

    [Fact]
    public async Task Author_opens_their_tour_and_gets_its_key_points_in_order_with_secrets_and_length()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TourSeed.MeasuredDraftQuay;

        var tour = await client.GetFromJsonAsync<TourWithKeyPointsDto>($"/api/exploration/tours/mine/{seeded.Id}", JsonOptions);

        tour!.Id.Should().Be(seeded.Id);
        tour.LengthInKm.Should().Be(seeded.LengthInKm);
        tour.KeyPoints.Select(keyPoint => keyPoint.Id)
            .Should().Equal(seeded.KeyPoints.OrderBy(keyPoint => keyPoint.Order).Select(keyPoint => keyPoint.Id));
        tour.KeyPoints.Select(keyPoint => keyPoint.Secret)
            .Should().Equal(seeded.KeyPoints.OrderBy(keyPoint => keyPoint.Order).Select(keyPoint => keyPoint.Secret));
        tour.KeyPoints.Should().OnlyContain(keyPoint => keyPoint.ImageUrl == ImageAddress.For(keyPoint.ImageId));
    }
}

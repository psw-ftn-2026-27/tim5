using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Games.Application.TreasureHuntPlaying;
using Games.Application.TreasureHunts;
using Games.Application.UploadedImages;
using Games.Tests.Integration.Seeds;
using Xunit;

namespace Games.Tests.Integration.TreasureHuntPlaying;

public class TreasureHuntPlayingQueryTests : BaseIntegrationTest
{
    public TreasureHuntPlayingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Attempt_shows_the_quiz_questions_with_their_answers_but_not_which_answer_is_correct()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        var quiz = TreasureHuntSeed.PublishedCityCenterHunt.Quiz!;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.GetAsync($"/api/games/treasure-hunts/{attempt.HuntId}/attempt");

        var body = await response.Content.ReadAsStringAsync();
        var shown = JsonSerializer.Deserialize<HuntAttemptDto>(body, JsonOptions);
        shown!.Quiz!.Questions.Should().BeEquivalentTo(
            quiz.Questions.Select(question => new HuntQuizQuestionDto(
                question.Text,
                question.Answers.Select(answer => answer.Text).ToList())),
            options => options.WithStrictOrdering());
        shown.LocationChallenge.Should().BeNull();
        body.Should().NotContainEquivalentOf("isCorrect");
    }

    [Fact]
    public async Task Attempt_shows_the_photos_of_the_active_challenge_with_which_points_are_discovered_but_not_where_the_points_are()
    {
        var attempt = TreasureHuntAttemptSeed.FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered;
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var entrance = hunt.LocationChallenges.Single(challenge => challenge.OrderNumber == attempt.SolvedChallengeCount);
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.GetAsync($"/api/games/treasure-hunts/{attempt.HuntId}/attempt");

        var body = await response.Content.ReadAsStringAsync();
        var shown = JsonSerializer.Deserialize<HuntAttemptDto>(body, JsonOptions);
        shown!.LocationChallenge!.OrderNumber.Should().Be(entrance.OrderNumber);
        shown.LocationChallenge.ChallengeCount.Should().Be(hunt.LocationChallenges.Count);
        shown.LocationChallenge.Photos.Should().BeEquivalentTo(
            entrance.HiddenPoints.Select(point => new HuntHiddenPointPhotoDto(
                ImageAddress.For(point.ImageId),
                attempt.DiscoveredPointIds.Contains(point.Id))));
        foreach (var point in entrance.HiddenPoints)
        {
            body.Should().NotContain(point.Location.Latitude.ToString(CultureInfo.InvariantCulture));
        }
    }

    [Fact]
    public async Task Treasure_shows_the_duration_of_the_attempt_and_only_the_titles_achieved_when_it_was_completed()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithACompletedGalleriesAttempt;
        var progress = PlayerProgressSeed.PlayerWhoCompletedTheGalleriesHunt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var treasure = await client.GetFromJsonAsync<TreasureDto>($"/api/games/treasure-hunts/{attempt.HuntId}/treasure", JsonOptions);

        treasure!.DurationInMinutes.Should().Be(attempt.Duration!.Value.TotalMinutes);
        treasure.Titles.Should().NotBeEmpty();
        treasure.Titles.Should().Equal(progress.AchievedTitles
            .Where(achieved => achieved.AchievedAt == attempt.CompletedAt)
            .Select(achieved => achieved.Title.Name));
    }
}

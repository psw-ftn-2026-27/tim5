using System.Text.Json;
using FluentAssertions;
using Games.Application.TreasureHuntPlaying;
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
}

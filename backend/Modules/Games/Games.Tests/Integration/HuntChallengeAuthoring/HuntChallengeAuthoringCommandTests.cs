using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.HuntChallengeAuthoring;
using Games.Application.Quizzes;
using Games.Domain.Quizzes;
using Games.Domain.TreasureHunts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.HuntChallengeAuthoring;

public class HuntChallengeAuthoringCommandTests : BaseIntegrationTest
{
    public HuntChallengeAuthoringCommandTests(GamesApiFactory factory) : base(factory) { }

    private static HuntQuizInputDto CreateQuizInput() =>
        new("Most slobode", "Pronađite odgovore ispod mosta.", new LocationDto(45.2386, 19.8650),
        [
            new QuestionDto("Koje godine je most otvoren?", [new AnswerDto("1981", true), new AnswerDto("1999", false)]),
            new QuestionDto("Kakav je most po konstrukciji?", [new AnswerDto("Lučni", false), new AnswerDto("Kosi viseći", true)])
        ]);

    private static HuntLocationChallengeInputDto CreateLocationChallengeInput() =>
        new("Dunavski kej", new LocationDto(45.2490, 19.8570));

    [Fact]
    public async Task Administrator_adds_a_quiz_which_is_stored_in_the_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id;
        var request = CreateQuizInput();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{huntId}/quiz", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Quiz;
        stored!.Name.Should().Be(request.Name);
        stored.Instructions.Should().Be(request.Instructions);
        stored.Location.Should().Be(new Location(request.Location.Latitude, request.Location.Longitude));
        stored.Questions.Should().BeEquivalentTo(request.Questions, options => options.WithStrictOrdering());
    }

    [Fact]
    public async Task Adding_a_second_quiz_is_rejected_and_the_first_quiz_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/quiz", CreateQuizInput());

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id).Quiz;
        stored!.Id.Should().Be(seeded.Quiz!.Id);
        stored.Name.Should().Be(seeded.Quiz.Name);
    }

    [Fact]
    public async Task Adding_a_quiz_to_a_hunt_that_does_not_exist_is_rejected_and_no_quiz_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var quizCountBefore = arrangeContext.Set<HuntQuiz>().Count();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/quiz", CreateQuizInput());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<HuntQuiz>().Count().Should().Be(quizCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_a_quiz_to_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}/quiz", CreateQuizInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_add_a_quiz_to_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}/quiz", CreateQuizInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_changes_the_quiz_of_a_hunt_and_the_new_values_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id;
        var request = CreateQuizInput();

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{huntId}/quiz", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Quiz;
        stored!.Name.Should().Be(request.Name);
        stored.Instructions.Should().Be(request.Instructions);
        stored.Location.Should().Be(new Location(request.Location.Latitude, request.Location.Longitude));
        stored.Questions.Should().BeEquivalentTo(request.Questions, options => options.WithStrictOrdering());
    }

    [Fact]
    public async Task Changing_the_quiz_of_a_hunt_with_invalid_data_is_rejected_and_nothing_changes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var request = CreateQuizInput() with { Questions = [] };

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/quiz", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id).Quiz;
        stored!.Name.Should().Be(seeded.Quiz!.Name);
        stored.Questions.Should().HaveCount(seeded.Quiz.Questions.Count);
    }

    [Fact]
    public async Task Changing_the_quiz_of_a_hunt_that_does_not_exist_is_rejected_and_no_quiz_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var quizCountBefore = arrangeContext.Set<HuntQuiz>().Count();

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/quiz", CreateQuizInput());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<HuntQuiz>().Count().Should().Be(quizCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_the_quiz_of_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}/quiz", CreateQuizInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_change_the_quiz_of_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}/quiz", CreateQuizInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_removes_the_quiz_and_it_is_no_longer_in_the_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{seeded.Id}/quiz");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id).Quiz.Should().BeNull();
        assertContext.Set<HuntQuiz>().Should().NotContain(quiz => quiz.Id == seeded.Quiz!.Id);
    }

    [Fact]
    public async Task Removing_the_quiz_of_a_hunt_without_one_is_rejected_and_the_hunt_stays_without_a_quiz()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id;

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{huntId}/quiz");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Quiz.Should().BeNull();
    }

    [Fact]
    public async Task Removing_the_quiz_of_a_hunt_that_does_not_exist_is_rejected_and_no_quiz_is_removed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var quizCountBefore = arrangeContext.Set<HuntQuiz>().Count();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/quiz");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<HuntQuiz>().Count().Should().Be(quizCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_the_quiz_of_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}/quiz");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_remove_the_quiz_of_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}/quiz");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_adds_a_location_challenge_which_is_stored_in_the_hunt_with_the_next_order_number()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id;
        var request = CreateLocationChallengeInput();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var challengeCountBefore = arrangeContext.TreasureHunts.Single(hunt => hunt.Id == huntId).LocationChallenges.Count;

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{huntId}/location-challenges", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).LocationChallenges;
        stored.Should().HaveCount(challengeCountBefore + 1);
        var added = stored.Single(challenge => challenge.Name == request.Name);
        added.OrderNumber.Should().Be(challengeCountBefore + 1);
        added.StartLocation.Should().Be(new Location(request.StartLocation.Latitude, request.StartLocation.Longitude));
        added.HiddenPoints.Should().BeEmpty();
    }

    [Fact]
    public async Task Adding_a_location_challenge_without_a_name_is_rejected_and_the_hunt_gets_no_new_challenge()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var challengeCountBefore = arrangeContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id).LocationChallenges.Count;

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges",
            CreateLocationChallengeInput() with { Name = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Should().HaveCount(challengeCountBefore);
    }

    [Fact]
    public async Task Adding_a_location_challenge_to_a_hunt_that_does_not_exist_is_rejected_and_no_challenge_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var challengeCountBefore = arrangeContext.Set<HuntLocationChallenge>().Count();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/location-challenges", CreateLocationChallengeInput());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<HuntLocationChallenge>().Count().Should().Be(challengeCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_a_location_challenge_to_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}/location-challenges",
            CreateLocationChallengeInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_add_a_location_challenge_to_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}/location-challenges",
            CreateLocationChallengeInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_changes_a_location_challenge_of_a_hunt_and_the_new_values_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challengeId = seeded.LocationChallenges[1].Id;
        var request = CreateLocationChallengeInput();

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{challengeId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId);
        stored.Name.Should().Be(request.Name);
        stored.StartLocation.Should().Be(new Location(request.StartLocation.Latitude, request.StartLocation.Longitude));
    }

    [Fact]
    public async Task Changing_a_location_challenge_to_one_without_a_name_is_rejected_and_nothing_changes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challenge = seeded.LocationChallenges[1];

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{challenge.Id}",
            CreateLocationChallengeInput() with { Name = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(storedChallenge => storedChallenge.Id == challenge.Id);
        stored.Name.Should().Be(challenge.Name);
    }

    [Fact]
    public async Task Changing_a_location_challenge_of_a_hunt_that_does_not_exist_is_rejected_and_nothing_changes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var challenge = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[1];

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/location-challenges/{challenge.Id}",
            CreateLocationChallengeInput());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.Set<HuntLocationChallenge>().Single(storedChallenge => storedChallenge.Id == challenge.Id);
        stored.Name.Should().Be(challenge.Name);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_location_challenge_of_a_hunt()
    {
        var client = Factory.CreateClient();
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seeded.LocationChallenges[1].Id}",
            CreateLocationChallengeInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_change_a_location_challenge_of_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seeded.LocationChallenges[1].Id}",
            CreateLocationChallengeInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_moves_a_location_challenge_and_the_new_order_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var moved = seeded.LocationChallenges[0];
        var other = seeded.LocationChallenges[1];
        var request = new HuntLocationChallengeMoveDto(other.OrderNumber);

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{moved.Id}/order", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id).LocationChallenges;
        stored.Single(challenge => challenge.Id == moved.Id).OrderNumber.Should().Be(other.OrderNumber);
        stored.Single(challenge => challenge.Id == other.Id).OrderNumber.Should().Be(moved.OrderNumber);
    }

    [Fact]
    public async Task Moving_a_location_challenge_to_an_order_number_outside_the_hunt_is_rejected_and_the_order_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var request = new HuntLocationChallengeMoveDto(seeded.LocationChallenges.Count + 1);

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seeded.LocationChallenges[0].Id}/order", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Select(challenge => new { challenge.Id, challenge.OrderNumber })
            .Should().BeEquivalentTo(seeded.LocationChallenges.Select(challenge => new { challenge.Id, challenge.OrderNumber }));
    }

    [Fact]
    public async Task Moving_a_location_challenge_of_a_hunt_that_does_not_exist_is_rejected_and_the_order_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var challenge = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[0];

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/location-challenges/{challenge.Id}/order",
            new HuntLocationChallengeMoveDto(1));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<HuntLocationChallenge>().Single(storedChallenge => storedChallenge.Id == challenge.Id)
            .OrderNumber.Should().Be(challenge.OrderNumber);
    }

    [Fact]
    public async Task Anonymous_user_cannot_move_a_location_challenge_of_a_hunt()
    {
        var client = Factory.CreateClient();
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seeded.LocationChallenges[0].Id}/order",
            new HuntLocationChallengeMoveDto(1));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_move_a_location_challenge_of_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.PutAsJsonAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seeded.LocationChallenges[0].Id}/order",
            new HuntLocationChallengeMoveDto(1));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_removes_a_location_challenge_and_it_is_no_longer_in_the_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challengeId = seeded.LocationChallenges[0].Id;

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{challengeId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Should().NotContain(challenge => challenge.Id == challengeId);
        assertContext.Set<HuntLocationChallenge>().Should().NotContain(challenge => challenge.Id == challengeId);
    }

    [Fact]
    public async Task Removing_a_location_challenge_that_is_not_in_the_hunt_is_rejected_and_the_hunt_keeps_its_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var challengeCountBefore = arrangeContext.TreasureHunts.Single(hunt => hunt.Id == huntId).LocationChallenges.Count;

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{huntId}/location-challenges/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId)
            .LocationChallenges.Should().HaveCount(challengeCountBefore);
    }

    [Fact]
    public async Task Removing_a_location_challenge_of_a_hunt_that_does_not_exist_is_rejected_and_the_challenge_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var challengeId = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[0].Id;

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/location-challenges/{challengeId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<HuntLocationChallenge>().Should().Contain(challenge => challenge.Id == challengeId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_location_challenge_of_a_hunt()
    {
        var client = Factory.CreateClient();
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seeded.LocationChallenges[0].Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_remove_a_location_challenge_of_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{seeded.Id}/location-challenges/{seeded.LocationChallenges[0].Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

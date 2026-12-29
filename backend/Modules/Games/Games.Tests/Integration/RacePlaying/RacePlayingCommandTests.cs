using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.RacePlaying;
using Games.Application.TreasureHunts;
using Games.Domain.HuntRaces;
using Games.Domain.PlayerProgresses;
using Games.Domain.TeamRuns;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Notifications.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.RacePlaying;

public class RacePlayingCommandTests : BaseIntegrationTest
{
    public RacePlayingCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Member_near_the_quiz_solves_it_and_the_whole_team_moves_to_the_first_location_challenge()
    {
        var run = TeamRunSeed.WolvesRunWithTheQuizActive;
        var userId = run.MemberIds[0];
        var client = Factory.CreateClientFor(userId, "explorer");

        var response = await client.PostAsJsonAsync(
            $"/api/games/open-races/{run.RaceId}/play/quiz-answers", new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<QuizResultDto>(JsonOptions);
        result.Should().Be(new QuizResultDto(1, 1, true));
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TeamRuns.Single(row => row.Id == run.Id);
        stored.SolvedChallengeCount.Should().Be(1);
        stored.AreaRadius.Should().NotBeNull();
        var step = stored.Steps.Should().ContainSingle().Subject;
        step.StepNumber.Should().Be(1);
        step.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_submit_the_quiz_of_a_race()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/open-races/{HuntRaceSeed.RunningGalleriesRace.Id}/play/quiz-answers", new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_submit_the_quiz_of_a_race()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/open-races/{HuntRaceSeed.RunningGalleriesRace.Id}/play/quiz-answers", new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_check_a_location_in_a_race()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/open-races/{HuntRaceSeed.RunningGalleriesRace.Id}/play/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_check_a_location_in_a_race()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/games/open-races/{HuntRaceSeed.RunningGalleriesRace.Id}/play/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Finish_job_stores_the_places_the_badges_and_the_xp_of_the_members_of_the_team_that_reached_the_treasure()
    {
        var race = HuntRaceSeed.GalleriesRaceWhoseTimeIsUp;
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var falcons = TeamRunSeed.FalconsRunThatReachedTheTreasure;
        var owls = TeamRunSeed.OwlsRunWithOnlyTheQuizSolved;

        await Factory.RunJobHandlerAsync(RaceFinishJobHandler.RaceFinishKind, race.Id);

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Single(row => row.Id == race.Id).Status.Should().Be(RaceStatus.Finished);
        var storedFalcons = assertContext.TeamRuns.Single(row => row.Id == falcons.Id);
        storedFalcons.Place.Should().Be(1);
        storedFalcons.Badge!.Place.Should().Be(1);
        storedFalcons.Badge.HuntName.Should().Be(hunt.Name);
        var storedOwls = assertContext.TeamRuns.Single(row => row.Id == owls.Id);
        storedOwls.Place.Should().Be(2);
        storedOwls.Badge!.Place.Should().Be(2);
        var progresses = assertContext.PlayerProgresses.ToList();
        foreach (var memberId in falcons.MemberIds)
        {
            var progress = progresses.Single(progress => progress.UserId == memberId);
            progress.XpGains.Should().ContainSingle(gain =>
                gain.Source == RaceFinisher.XpSource && gain.SourceId == race.Id && gain.Xp == hunt.Xp);
            progress.AchievedTitles.Select(achieved => achieved.Title).Should().Equal(Title.Explorer);
        }
        progresses.Where(progress => owls.MemberIds.Contains(progress.UserId))
            .SelectMany(progress => progress.XpGains)
            .Should().BeEmpty();
    }

    // The hunt's XP brings every member of the falcons their first title, and nothing to the owls.
    [Fact]
    public async Task Finish_job_notifies_only_the_members_of_the_team_whose_progress_changed()
    {
        var race = HuntRaceSeed.GalleriesRaceWhoseTimeIsUp;
        var falcons = TeamRunSeed.FalconsRunThatReachedTheTreasure;

        await Factory.RunJobHandlerAsync(RaceFinishJobHandler.RaceFinishKind, race.Id);

        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Select(notification => notification.RecipientId).ToList()
            .Should().BeEquivalentTo(falcons.MemberIds);
    }
}

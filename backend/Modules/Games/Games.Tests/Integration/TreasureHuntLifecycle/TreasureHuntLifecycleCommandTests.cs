using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.TreasureHuntLifecycle;
using Games.Domain.SocialChallenges;
using Games.Domain.TreasureHuntAttempts;
using Games.Domain.TreasureHunts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Notifications.Domain.Notifications;
using Notifications.Infrastructure.Persistence;
using Payment.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TreasureHuntLifecycle;

public class TreasureHuntLifecycleCommandTests : BaseIntegrationTest
{
    public TreasureHuntLifecycleCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_publishes_a_paid_hunt_and_payment_lists_it_at_that_price()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftRiversideHuntReadyForPublishing.Id;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var productCountBefore = arrangeContext.Products.Count();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{huntId}/publish", new PriceDto(false, 500));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Published);
        using var paymentContext = Factory.CreateContext<PaymentDbContext>();
        paymentContext.Products.Count().Should().Be(productCountBefore + 1);
        var product = paymentContext.Products.Single(product => product.EntityId == huntId);
        product.Price.Value.Should().Be(500);
        product.OwnerId.Should().Be(WellKnownUsers.Administrator);
    }

    [Fact]
    public async Task Administrator_publishes_a_free_hunt_and_payment_lists_no_product_for_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftRiversideHuntReadyForPublishing.Id;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var productCountBefore = arrangeContext.Products.Count();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{huntId}/publish", new PriceDto(true, 0));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Published);
        using var paymentContext = Factory.CreateContext<PaymentDbContext>();
        paymentContext.Products.Count().Should().Be(productCountBefore);
        paymentContext.Products.Should().NotContain(product => product.EntityId == huntId);
    }

    [Fact]
    public async Task Incomplete_hunt_is_not_published_stays_a_draft_and_payment_lists_no_product_for_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var productCountBefore = arrangeContext.Products.Count();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{huntId}/publish", new PriceDto(false, 500));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Draft);
        using var paymentContext = Factory.CreateContext<PaymentDbContext>();
        paymentContext.Products.Count().Should().Be(productCountBefore);
        paymentContext.Products.Should().NotContain(product => product.EntityId == huntId);
    }

    [Fact]
    public async Task Publishing_a_hunt_that_does_not_exist_is_rejected_and_payment_lists_no_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var productCountBefore = arrangeContext.Products.Count();

        var response = await client.PostAsJsonAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/publish", new PriceDto(false, 500));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var paymentContext = Factory.CreateContext<PaymentDbContext>();
        paymentContext.Products.Count().Should().Be(productCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_publish_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{TreasureHuntSeed.DraftRiversideHuntReadyForPublishing.Id}/publish", new PriceDto(false, 500));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_publish_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{TreasureHuntSeed.DraftRiversideHuntReadyForPublishing.Id}/publish", new PriceDto(false, 500));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_retires_a_published_hunt_and_it_is_stored_as_retired()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.PublishedCityCenterHunt.Id;

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Retired);
    }

    [Fact]
    public async Task Draft_hunt_is_not_retired_and_stays_a_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id;

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Draft);
    }

    [Fact]
    public async Task Retiring_a_hunt_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_retire_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.PublishedCityCenterHunt.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_retire_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.PublishedCityCenterHunt.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_archives_a_draft_hunt_and_it_is_stored_as_archived()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id;

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Archived);
    }

    [Fact]
    public async Task Administrator_archives_a_retired_hunt_and_its_completed_attempts_get_the_badges_for_their_places()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.RetiredMuseumHunt.Id;

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Archived);
        var placesByAttemptId = assertContext.TreasureHuntAttempts
            .Where(attempt => attempt.HuntId == huntId)
            .ToDictionary(attempt => attempt.Id, attempt => attempt.Badge == null ? (int?)null : attempt.Badge.Place);
        placesByAttemptId[TreasureHuntAttemptSeed.PlayerWhoCompletedTheMuseumHuntInOneHour.Id].Should().Be(1);
        placesByAttemptId[TreasureHuntAttemptSeed.PlayerWhoCompletedTheMuseumHuntInTwoHours.Id].Should().Be(2);
        placesByAttemptId[TreasureHuntAttemptSeed.PlayerWhoCompletedTheMuseumHuntInThreeHours.Id].Should().Be(3);
        placesByAttemptId[TreasureHuntAttemptSeed.PlayerWithAnInterruptedMuseumAttempt.Id].Should().BeNull();
    }

    [Fact]
    public async Task Administrator_archives_a_retired_hunt_and_each_player_on_its_podium_is_notified_of_their_badge_but_the_fourth_is_not()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var hunt = TreasureHuntSeed.RetiredMuseumHunt;
        TreasureHuntAttempt[] podium =
        [
            TreasureHuntAttemptSeed.PlayerWhoCompletedTheMuseumHuntInOneHour,
            TreasureHuntAttemptSeed.PlayerWhoCompletedTheMuseumHuntInTwoHours,
            TreasureHuntAttemptSeed.PlayerWhoCompletedTheMuseumHuntInThreeHours
        ];
        var fourth = TreasureHuntAttemptSeed.PlayerWhoCompletedTheMuseumHuntInFourHours;
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var notificationCountBefore = arrangeContext.Notifications.Count();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{hunt.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var gamesContext = Factory.CreateContext<GamesDbContext>();
        var badgesByAttemptId = gamesContext.TreasureHuntAttempts
            .Where(attempt => attempt.HuntId == hunt.Id && attempt.Badge != null)
            .ToDictionary(attempt => attempt.Id, attempt => attempt.Badge!);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Count().Should().Be(notificationCountBefore + podium.Length);
        foreach (var attempt in podium)
        {
            var notification = assertContext.Notifications.Single(row => row.RecipientId == attempt.UserId);
            notification.Type.Should().Be(NotificationType.Challenge);
            notification.Text.Should().Contain(badgesByAttemptId[attempt.Id].ComposeName(hunt.Name));
            notification.Link.Should().Be("/games/progress");
        }
        assertContext.Notifications.Should().NotContain(notification => notification.RecipientId == fourth.UserId);
    }

    [Fact]
    public async Task Published_hunt_is_not_archived_stays_published_and_no_one_is_notified()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.PublishedCityCenterHunt.Id;
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var notificationCountBefore = arrangeContext.Notifications.Count();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == huntId).Status.Should().Be(ChallengeStatus.Published);
        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Count().Should().Be(notificationCountBefore);
    }

    [Fact]
    public async Task Archiving_a_hunt_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_archive_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_archive_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_deletes_a_draft_hunt_and_neither_it_nor_its_challenges_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var seededChallengeIds = seeded.LocationChallenges.Select(challenge => challenge.Id).ToList();
        var seededPointIds = seeded.LocationChallenges.SelectMany(challenge => challenge.HiddenPoints).Select(point => point.Id).ToList();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.TreasureHunts.Count();
        var quizCountBefore = arrangeContext.Set<HuntQuiz>().Count();
        var challengeCountBefore = arrangeContext.Set<HuntLocationChallenge>().Count();
        var pointCountBefore = arrangeContext.Set<HuntHiddenPoint>().Count();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{seeded.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Count().Should().Be(huntCountBefore - 1);
        assertContext.TreasureHunts.Should().NotContain(hunt => hunt.Id == seeded.Id);
        assertContext.Set<HuntQuiz>().Count().Should().Be(quizCountBefore - 1);
        assertContext.Set<HuntQuiz>().Should().NotContain(quiz => quiz.Id == seeded.Quiz!.Id);
        assertContext.Set<HuntLocationChallenge>().Count().Should().Be(challengeCountBefore - seededChallengeIds.Count);
        assertContext.Set<HuntLocationChallenge>().Should().NotContain(challenge => seededChallengeIds.Contains(challenge.Id));
        assertContext.Set<HuntHiddenPoint>().Count().Should().Be(pointCountBefore - seededPointIds.Count);
        assertContext.Set<HuntHiddenPoint>().Should().NotContain(point => seededPointIds.Contains(point.Id));
    }

    [Fact]
    public async Task Deleting_a_hunt_that_does_not_exist_is_rejected_and_nothing_is_deleted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var huntCountBefore = arrangeContext.TreasureHunts.Count();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Count().Should().Be(huntCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_delete_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

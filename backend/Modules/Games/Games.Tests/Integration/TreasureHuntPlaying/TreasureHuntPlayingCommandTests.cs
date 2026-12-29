using System.Net;
using System.Net.Http.Json;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Games.Application.DeadlineTracking;
using Games.Application.PlayerProgresses;
using Games.Application.TreasureHuntPlaying;
using Games.Application.TreasureHunts;
using Games.Domain.PlayerProgresses;
using Games.Domain.TreasureHuntAttempts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Notifications.Domain.Notifications;
using Notifications.Infrastructure.Persistence;
using Shared.Domain.Jobs;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.TreasureHuntPlaying;

public class TreasureHuntPlayingCommandTests : BaseIntegrationTest
{
    public TreasureHuntPlayingCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_starts_a_bought_hunt_at_its_quiz_and_the_attempt_is_stored_with_its_expiry_scheduled_for_its_deadline()
    {
        var userId = TouristPositionSeed.SecondExplorerAtLibertySquare.UserId;
        var client = Factory.CreateClientFor(userId, "explorer");
        var huntId = TreasureHuntSeed.PublishedCityCenterHunt.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.TreasureHuntAttempts.Count();
        var startedAfter = DateTime.UtcNow;

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/attempt", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Count().Should().Be(attemptCountBefore + 1);
        var stored = assertContext.TreasureHuntAttempts.Single(attempt => attempt.HuntId == huntId && attempt.UserId == userId);
        stored.Status.Should().Be(AttemptStatus.Started);
        stored.StartedAt.Should().BeCloseTo(startedAfter, TimeSpan.FromMinutes(1));
        var job = Factory.GetScheduledJob(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, stored.Id);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, stored.ExpiresAt));
    }

    [Fact]
    public async Task Starting_a_paid_hunt_the_explorer_has_not_bought_is_rejected_and_no_attempt_is_stored()
    {
        var userId = TouristPositionSeed.OldTownBuyerAtLibertySquare.UserId;
        var client = Factory.CreateClientFor(userId, "explorer");
        var huntId = TreasureHuntSeed.PublishedCityCenterHunt.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.TreasureHuntAttempts.Count();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/attempt", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Count().Should().Be(attemptCountBefore);
        assertContext.TreasureHuntAttempts.Should().NotContain(attempt => attempt.UserId == userId);
    }

    [Fact]
    public async Task Starting_without_a_saved_position_is_rejected_and_no_attempt_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var huntId = TreasureHuntSeed.PublishedCityCenterHunt.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.TreasureHuntAttempts.Count();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/attempt", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Count().Should().Be(attemptCountBefore);
        assertContext.TreasureHuntAttempts.Should().NotContain(attempt => attempt.UserId == WellKnownUsers.Explorer);
    }

    [Fact]
    public async Task Anonymous_user_cannot_start_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.PublishedCityCenterHunt.Id}/attempt", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_start_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{TreasureHuntSeed.PublishedCityCenterHunt.Id}/attempt", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Explorer_abandons_a_hunt_and_the_attempt_is_stored_as_interrupted_with_its_expiry_cancelled()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{attempt.HuntId}/attempt/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id).Status.Should().Be(AttemptStatus.Interrupted);
        var job = Factory.GetScheduledJob(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Cancelled, attempt.ExpiresAt));
    }

    [Fact]
    public async Task Abandoning_without_a_started_attempt_is_rejected_and_no_attempt_is_interrupted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var huntId = TreasureHuntSeed.PublishedCityCenterHunt.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var interruptedCountBefore = arrangeContext.TreasureHuntAttempts.Count(attempt => attempt.Status == AttemptStatus.Interrupted);

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/attempt/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Count(attempt => attempt.Status == AttemptStatus.Interrupted).Should().Be(interruptedCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_abandon_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/treasure-hunts/{TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.HuntId}/attempt/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_abandon_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/games/treasure-hunts/{TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.HuntId}/attempt/abandon", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Expiry_job_interrupts_an_attempt_whose_deadline_has_passed()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttemptPastItsDeadline;

        await Factory.RunJobHandlerAsync(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id).Status.Should().Be(AttemptStatus.Interrupted);
    }

    [Fact]
    public async Task Explorer_submits_enough_correct_answers_gets_the_result_and_the_attempt_is_stored_with_the_quiz_solved_a_new_deadline_and_its_expiry_moved_to_it()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");
        var submittedAfter = DateTime.UtcNow;

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{attempt.HuntId}/attempt/quiz-answers", new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<QuizResultDto>(JsonOptions);
        result.Should().Be(new QuizResultDto(1, 1, true));
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id);
        stored.SolvedChallengeCount.Should().Be(1);
        stored.AreaRadius.Should().NotBeNull();
        stored.ExpiresAt.Should().BeCloseTo(submittedAfter.AddHours(24), TimeSpan.FromMinutes(1));
        var job = Factory.GetScheduledJob(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, stored.ExpiresAt));
    }

    [Fact]
    public async Task Solving_the_quiz_moves_the_attempts_reminder_to_its_new_deadline_and_schedules_a_new_send_job()
    {
        var seeded = DeadlineReminderSeed.OneHourBeforeAStartedCityCenterAttempt;
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{attempt.HuntId}/attempt/quiz-answers", new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var newDeadline = assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id).ExpiresAt;
        var stored = assertContext.DeadlineReminders.Single(reminder => reminder.Id == seeded.Id);
        stored.Deadline.Should().Be(newDeadline);
        stored.ScheduleId.Should().NotBeNull();
        stored.ScheduleId.Should().NotBe(seeded.ScheduleId!.Value);
        var job = Factory.GetScheduledJob(DeadlineReminderJobHandler.ReminderKind, stored.ScheduleId!.Value);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, newDeadline.AddHours(-1)));
    }

    [Fact]
    public async Task Submitting_quiz_answers_without_a_started_attempt_is_rejected_and_no_attempt_is_changed()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var huntId = TreasureHuntSeed.PublishedCityCenterHunt.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var solvedCountBefore = arrangeContext.TreasureHuntAttempts.Count(attempt => attempt.SolvedChallengeCount > 0);

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{huntId}/attempt/quiz-answers", new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Count(attempt => attempt.SolvedChallengeCount > 0).Should().Be(solvedCountBefore);
        assertContext.TreasureHuntAttempts.Should().NotContain(attempt => attempt.UserId == WellKnownUsers.SecondExplorer);
    }

    [Fact]
    public async Task Submission_missing_an_answer_is_rejected_and_the_attempt_is_unchanged()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{attempt.HuntId}/attempt/quiz-answers", new QuizSubmissionDto([]));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id);
        stored.SolvedChallengeCount.Should().Be(0);
        stored.AreaRadius.Should().BeNull();
        stored.ExpiresAt.Should().Be(attempt.ExpiresAt);
    }

    [Fact]
    public async Task Anonymous_user_cannot_submit_quiz_answers()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.HuntId}/attempt/quiz-answers",
            new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_submit_quiz_answers()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/treasure-hunts/{TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.HuntId}/attempt/quiz-answers",
            new QuizSubmissionDto([0]));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Explorer_discovers_the_last_hidden_point_of_the_hunt_learns_it_is_completed_and_the_attempt_is_stored_as_completed_with_the_hunt_xp_in_their_progress_and_its_expiry_cancelled()
    {
        var attempt = TreasureHuntAttemptSeed.TouristOnFortressWithAGalleriesAttemptInItsLastChallenge;
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");
        var checkedAfter = DateTime.UtcNow;

        var response = await client.PostAsync($"/api/games/treasure-hunts/{hunt.Id}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<HuntLocationCheckResultDto>(JsonOptions);
        result.Should().Be(new HuntLocationCheckResultDto(true));
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id);
        stored.Status.Should().Be(AttemptStatus.Completed);
        stored.CompletedAt.Should().BeCloseTo(checkedAfter, TimeSpan.FromMinutes(1));
        var progress = assertContext.PlayerProgresses.Single(row => row.UserId == attempt.UserId);
        progress.XpGains.Should().ContainSingle(gain =>
            gain.Source == HuntLocationChecker.XpSource && gain.SourceId == hunt.Id && gain.Xp == hunt.Xp);
        var job = Factory.GetScheduledJob(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Cancelled, attempt.ExpiresAt));
    }

    [Fact]
    public async Task Explorer_completes_the_hunt_in_the_shortest_time_and_only_the_player_who_was_third_is_notified_of_dropping_out_of_the_top_three()
    {
        var attempt = TreasureHuntAttemptSeed.TouristOnFortressWithAGalleriesAttemptInItsLastChallenge;
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var formerThird = TreasureHuntAttemptSeed.PlayerWithTheThirdCompletedGalleriesAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");
        var leaderboardLink = $"/games/hunts/{hunt.Id}/leaderboard";
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var notificationCountBefore = arrangeContext.Notifications.Count(row => row.Link == leaderboardLink);

        var response = await client.PostAsync($"/api/games/treasure-hunts/{hunt.Id}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<NotificationsDbContext>();
        assertContext.Notifications.Count(row => row.Link == leaderboardLink).Should().Be(notificationCountBefore + 1);
        var notification = assertContext.Notifications.Single(row => row.RecipientId == formerThird.UserId);
        notification.Type.Should().Be(NotificationType.Challenge);
        notification.Text.Should().Contain(hunt.Name);
        notification.Link.Should().Be(leaderboardLink);
    }

    [Fact]
    public async Task Explorer_who_completes_a_hunt_whose_xp_fulfils_their_goal_is_notified_of_that_goal_once()
    {
        var attempt = TreasureHuntAttemptSeed.TouristOnFortressWithAGalleriesAttemptInItsLastChallenge;
        var goal = PlayerProgressSeed.TouristOnFortressCloseToATitleWithAnActiveGoal.Goals[0];
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{attempt.HuntId}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var gamesContext = Factory.CreateContext<GamesDbContext>();
        gamesContext.PlayerProgresses.Single(row => row.UserId == attempt.UserId)
            .Goals.Single(row => row.Id == goal.Id).Status.Should().Be(GoalStatus.Fulfilled);
        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Where(row => row.RecipientId == attempt.UserId).ToList()
            .Should().ContainSingle(notification => notification.Text.Contains(GoalTitle.Compose(goal.Type, goal.TargetValue)));
    }

    [Fact]
    public async Task Explorer_discovers_the_last_hidden_point_of_a_challenge_that_is_not_the_last_and_the_attempt_is_stored_with_the_next_challenge_active_and_its_expiry_moved_to_the_new_deadline()
    {
        var attempt = TreasureHuntAttemptSeed.FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered;
        var hunt = TreasureHuntSeed.PublishedGalleriesHunt;
        var exit = hunt.LocationChallenges[1];
        var farthestExitPointDistance = exit.HiddenPoints.Max(point => exit.StartLocation.DistanceTo(point.Location));
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");
        var checkedAfter = DateTime.UtcNow;

        var response = await client.PostAsync($"/api/games/treasure-hunts/{hunt.Id}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<HuntLocationCheckResultDto>(JsonOptions);
        result.Should().Be(new HuntLocationCheckResultDto(false));
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id);
        stored.Status.Should().Be(AttemptStatus.Started);
        stored.SolvedChallengeCount.Should().Be(exit.OrderNumber);
        stored.DiscoveredPointIds.Should().BeEmpty();
        stored.AreaRadius.Should().BeInRange(farthestExitPointDistance, farthestExitPointDistance + 100);
        stored.ExpiresAt.Should().BeCloseTo(checkedAfter.AddHours(24), TimeSpan.FromMinutes(1));
        var job = Factory.GetScheduledJob(TreasureHuntAttemptExpiryJobHandler.AttemptExpiryKind, attempt.Id);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, stored.ExpiresAt));
    }

    [Fact]
    public async Task Solving_a_challenge_that_is_not_the_last_moves_the_attempts_reminder_to_its_new_deadline_and_schedules_a_new_send_job()
    {
        var seeded = DeadlineReminderSeed.SixHoursBeforeAGalleriesAttemptWithOneEntrancePointDiscovered;
        var attempt = TreasureHuntAttemptSeed.FortressBuyerWithAGalleriesAttemptWithOneEntrancePointDiscovered;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{attempt.HuntId}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var newDeadline = assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id).ExpiresAt;
        var stored = assertContext.DeadlineReminders.Single(reminder => reminder.Id == seeded.Id);
        stored.Deadline.Should().Be(newDeadline);
        stored.ScheduleId.Should().NotBeNull();
        stored.ScheduleId.Should().NotBe(seeded.ScheduleId!.Value);
        var job = Factory.GetScheduledJob(DeadlineReminderJobHandler.ReminderKind, stored.ScheduleId!.Value);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, newDeadline.AddHours(-6)));
    }

    [Fact]
    public async Task Checking_a_location_without_a_started_attempt_is_rejected_and_nothing_is_stored()
    {
        var userId = TouristPositionSeed.SecondExplorerAtLibertySquare.UserId;
        var client = Factory.CreateClientFor(userId, "explorer");
        var huntId = TreasureHuntSeed.PublishedGalleriesHunt.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var progressCountBefore = arrangeContext.PlayerProgresses.Count();

        var response = await client.PostAsync($"/api/games/treasure-hunts/{huntId}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.PlayerProgresses.Count().Should().Be(progressCountBefore);
        assertContext.PlayerProgresses.Should().NotContain(progress => progress.UserId == userId);
        assertContext.TreasureHuntAttempts.Should().NotContain(attempt => attempt.UserId == userId);
    }

    [Fact]
    public async Task Checking_a_location_far_from_every_hidden_point_is_rejected_and_the_attempt_is_unchanged()
    {
        var attempt = TreasureHuntAttemptSeed.TouristOnOldTownWithAGalleriesAttemptInItsFirstChallenge;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsync($"/api/games/treasure-hunts/{attempt.HuntId}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHuntAttempts.Single(row => row.Id == attempt.Id);
        stored.Status.Should().Be(AttemptStatus.Started);
        stored.SolvedChallengeCount.Should().Be(attempt.SolvedChallengeCount);
        stored.DiscoveredPointIds.Should().BeEmpty();
        stored.ExpiresAt.Should().Be(attempt.ExpiresAt);
    }

    [Fact]
    public async Task Anonymous_user_cannot_check_a_location_in_a_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/treasure-hunts/{TreasureHuntSeed.PublishedGalleriesHunt.Id}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_check_a_location_in_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/games/treasure-hunts/{TreasureHuntSeed.PublishedGalleriesHunt.Id}/attempt/location-check", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

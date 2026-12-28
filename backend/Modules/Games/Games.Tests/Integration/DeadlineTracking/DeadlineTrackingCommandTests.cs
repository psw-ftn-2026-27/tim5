using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.DeadlineTracking;
using Games.Domain.DeadlineReminders;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Notifications.Domain.Notifications;
using Notifications.Infrastructure.Persistence;
using Shared.Domain.Jobs;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.DeadlineTracking;

public class DeadlineTrackingCommandTests : BaseIntegrationTest
{
    public DeadlineTrackingCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_sets_a_reminder_for_their_deadline_and_it_is_stored_with_its_send_job_scheduled_before_the_deadline()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedKarlovciAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PutAsJsonAsync(
            "/api/games/deadlines/reminder", new ReminderInputDto(DeadlineKind.HuntAttempt, attempt.Id, 6), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.DeadlineReminders.Single(reminder => reminder.DeadlineId == attempt.Id);
        stored.UserId.Should().Be(attempt.UserId);
        stored.HoursBefore.Should().Be(6);
        stored.Deadline.Should().Be(attempt.ExpiresAt);
        var job = Factory.GetScheduledJob(DeadlineReminderJobHandler.ReminderKind, stored.ScheduleId!.Value);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, attempt.ExpiresAt.AddHours(-6)));
    }

    [Fact]
    public async Task Reminder_whose_time_has_passed_is_rejected_and_nothing_is_stored()
    {
        var progress = PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline;
        var goalId = progress.Goals[0].Id;
        var client = Factory.CreateClientFor(progress.UserId, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var reminderCountBefore = arrangeContext.DeadlineReminders.Count();

        var response = await client.PutAsJsonAsync(
            "/api/games/deadlines/reminder", new ReminderInputDto(DeadlineKind.Goal, goalId, 1), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.DeadlineReminders.Count().Should().Be(reminderCountBefore);
        assertContext.DeadlineReminders.Should().NotContain(reminder => reminder.DeadlineId == goalId);
    }

    [Fact]
    public async Task Reminder_for_another_players_deadline_is_not_found_and_nothing_is_stored()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedKarlovciAttempt;
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var reminderCountBefore = arrangeContext.DeadlineReminders.Count();

        var response = await client.PutAsJsonAsync(
            "/api/games/deadlines/reminder", new ReminderInputDto(DeadlineKind.HuntAttempt, attempt.Id, 6), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.DeadlineReminders.Count().Should().Be(reminderCountBefore);
        assertContext.DeadlineReminders.Should().NotContain(reminder => reminder.DeadlineId == attempt.Id);
    }

    [Fact]
    public async Task Anonymous_user_cannot_set_a_reminder()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/games/deadlines/reminder",
            new ReminderInputDto(DeadlineKind.HuntAttempt, TreasureHuntAttemptSeed.PlayerWithAStartedKarlovciAttempt.Id, 6),
            JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_set_a_reminder()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync(
            "/api/games/deadlines/reminder",
            new ReminderInputDto(DeadlineKind.HuntAttempt, TreasureHuntAttemptSeed.PlayerWithAStartedKarlovciAttempt.Id, 6),
            JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Explorer_removes_a_reminder_and_it_is_no_longer_set()
    {
        var seeded = DeadlineReminderSeed.SixHoursBeforeAnActiveGoal;
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var response = await client.DeleteAsync($"/api/games/deadlines/reminder?kind=Goal&deadlineId={seeded.DeadlineId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.DeadlineReminders.Single(reminder => reminder.Id == seeded.Id);
        stored.HoursBefore.Should().BeNull();
        stored.ScheduleId.Should().BeNull();
    }

    [Fact]
    public async Task Removing_a_reminder_that_was_never_set_is_not_found_and_no_reminder_changes()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedKarlovciAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var setReminderCountBefore = arrangeContext.DeadlineReminders.Count(reminder => reminder.HoursBefore != null);

        var response = await client.DeleteAsync($"/api/games/deadlines/reminder?kind=HuntAttempt&deadlineId={attempt.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.DeadlineReminders.Count(reminder => reminder.HoursBefore != null).Should().Be(setReminderCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_reminder()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync(
            $"/api/games/deadlines/reminder?kind=Goal&deadlineId={DeadlineReminderSeed.SixHoursBeforeAnActiveGoal.DeadlineId}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_remove_a_reminder()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync(
            $"/api/games/deadlines/reminder?kind=Goal&deadlineId={DeadlineReminderSeed.SixHoursBeforeAnActiveGoal.DeadlineId}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Send_job_sends_the_player_one_reminder_of_their_goal_with_a_link_to_the_goals()
    {
        var seeded = DeadlineReminderSeed.SixHoursBeforeAnActiveGoal;
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var notificationCountBefore = arrangeContext.Notifications.Count();

        await Factory.RunJobHandlerAsync(DeadlineReminderJobHandler.ReminderKind, seeded.ScheduleId!.Value);

        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Count().Should().Be(notificationCountBefore + 1);
        var notification = notificationsContext.Notifications.Single(row => row.RecipientId == seeded.UserId);
        notification.Type.Should().Be(NotificationType.Challenge);
        notification.Link.Should().Be("/games/goals");
        using var gamesContext = Factory.CreateContext<GamesDbContext>();
        gamesContext.DeadlineReminders.Single(reminder => reminder.Id == seeded.Id).SentAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Send_job_sends_the_player_one_reminder_of_their_hunt_attempt_with_a_link_to_the_attempt()
    {
        var seeded = DeadlineReminderSeed.OneHourBeforeAStartedCityCenterAttempt;
        var huntId = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt.HuntId;
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var notificationCountBefore = arrangeContext.Notifications.Count();

        await Factory.RunJobHandlerAsync(DeadlineReminderJobHandler.ReminderKind, seeded.ScheduleId!.Value);

        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Count().Should().Be(notificationCountBefore + 1);
        var notification = notificationsContext.Notifications.Single(row => row.RecipientId == seeded.UserId);
        notification.Type.Should().Be(NotificationType.Challenge);
        notification.Link.Should().Be($"/games/hunts/{huntId}/attempt");
    }

    [Fact]
    public async Task Send_job_of_a_stale_schedule_sends_nothing()
    {
        var seeded = DeadlineReminderSeed.MovedWithAGalleriesAttemptInItsFirstChallenge;
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var notificationCountBefore = arrangeContext.Notifications.Count();

        await Factory.RunJobHandlerAsync(DeadlineReminderJobHandler.ReminderKind, DeadlineReminderSeed.StaleScheduleOfTheMovedReminder);

        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Count().Should().Be(notificationCountBefore);
        using var gamesContext = Factory.CreateContext<GamesDbContext>();
        gamesContext.DeadlineReminders.Single(reminder => reminder.Id == seeded.Id).SentAt.Should().BeNull();
    }
}

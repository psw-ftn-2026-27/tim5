using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.DeadlineTracking;
using Games.Application.GoalSetting;
using Games.Domain.PlayerProgresses;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Domain.Notifications;
using Notifications.Infrastructure.Persistence;
using Shared.Domain.Jobs;
using Shared.Jobs.Contracts;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GoalSetting;

public class GoalSettingCommandTests : BaseIntegrationTest
{
    private static readonly DateTime FutureDeadline = new(2030, 6, 1, 12, 0, 0, DateTimeKind.Utc);

    public GoalSettingCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_sets_a_goal_and_it_is_stored_as_active_without_progress()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var request = new GoalInputDto(GoalType.SolveLocationChallenges, 3, FutureDeadline);
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var goalCountBefore = arrangeContext.PlayerProgresses.SelectMany(progress => progress.Goals).Count();

        var response = await client.PostAsJsonAsync("/api/games/goals", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.PlayerProgresses.SelectMany(progress => progress.Goals).Count().Should().Be(goalCountBefore + 1);
        var stored = assertContext.PlayerProgresses.Single(progress => progress.UserId == WellKnownUsers.SecondExplorer)
            .Goals.Should().ContainSingle().Subject;
        stored.Type.Should().Be(request.Type);
        stored.TargetValue.Should().Be(request.TargetValue);
        stored.Deadline.Should().Be(request.Deadline);
        stored.Status.Should().Be(GoalStatus.Active);
        stored.Progress.Should().Be(0);
    }

    [Fact]
    public async Task A_sixth_active_goal_is_rejected_and_nothing_is_stored()
    {
        var seeded = PlayerProgressSeed.PlayerWithFiveActiveGoals;
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var goalCountBefore = arrangeContext.PlayerProgresses.SelectMany(progress => progress.Goals).Count();

        var response = await client.PostAsJsonAsync("/api/games/goals", new GoalInputDto(GoalType.CollectXp, 100, FutureDeadline));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.PlayerProgresses.SelectMany(progress => progress.Goals).Count().Should().Be(goalCountBefore);
        assertContext.PlayerProgresses.Single(progress => progress.Id == seeded.Id).Goals.Should().HaveCount(seeded.Goals.Count);
    }

    [Fact]
    public async Task Anonymous_user_cannot_set_a_goal()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/goals", new GoalInputDto(GoalType.CollectXp, 100, FutureDeadline));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_set_a_goal()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/games/goals", new GoalInputDto(GoalType.CollectXp, 100, FutureDeadline));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Explorer_changes_an_active_goal_and_the_new_deadline_and_target_are_stored()
    {
        var seeded = PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline;
        var goalId = seeded.Goals[0].Id;
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");
        var request = new GoalChangeDto(300, FutureDeadline);

        var response = await client.PutAsJsonAsync($"/api/games/goals/{goalId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.PlayerProgresses.Single(progress => progress.Id == seeded.Id)
            .Goals.Single(goal => goal.Id == goalId);
        stored.TargetValue.Should().Be(request.TargetValue);
        stored.Deadline.Should().Be(request.Deadline);
        stored.Status.Should().Be(GoalStatus.Active);
    }

    [Fact]
    public async Task Changing_a_goals_deadline_moves_its_reminder_to_the_same_time_before_the_new_deadline_and_schedules_a_new_send_job()
    {
        var seeded = DeadlineReminderSeed.SixHoursBeforeAnActiveGoal;
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/goals/{seeded.DeadlineId}", new GoalChangeDto(200, FutureDeadline));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.DeadlineReminders.Single(reminder => reminder.Id == seeded.Id);
        stored.Deadline.Should().Be(FutureDeadline);
        stored.HoursBefore.Should().Be(seeded.HoursBefore);
        stored.ScheduleId.Should().NotBeNull();
        stored.ScheduleId.Should().NotBe(seeded.ScheduleId!.Value);
        var job = Factory.GetScheduledJob(DeadlineReminderJobHandler.ReminderKind, stored.ScheduleId!.Value);
        job.Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, FutureDeadline.AddHours(-6)));
    }

    [Fact]
    public async Task Shortening_a_goals_deadline_past_its_reminder_removes_the_reminder_and_the_player_is_notified_with_a_link_to_their_deadlines()
    {
        var seeded = DeadlineReminderSeed.SixHoursBeforeAnActiveGoal;
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");
        using var arrangeContext = Factory.CreateContext<NotificationsDbContext>();
        var notificationCountBefore = arrangeContext.Notifications.Count();

        var response = await client.PutAsJsonAsync(
            $"/api/games/goals/{seeded.DeadlineId}", new GoalChangeDto(200, DateTime.UtcNow.AddHours(2)));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var gamesContext = Factory.CreateContext<GamesDbContext>();
        var stored = gamesContext.DeadlineReminders.Single(reminder => reminder.Id == seeded.Id);
        stored.HoursBefore.Should().BeNull();
        stored.ScheduleId.Should().BeNull();
        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Count().Should().Be(notificationCountBefore + 1);
        var notification = notificationsContext.Notifications.Single(row => row.RecipientId == seeded.UserId);
        notification.Type.Should().Be(NotificationType.Challenge);
        notification.Link.Should().Be("/games/deadlines");
    }

    [Fact]
    public async Task Explorer_who_lowers_a_goals_target_to_the_progress_has_it_stored_as_fulfilled_and_is_notified_once()
    {
        var seeded = PlayerProgressSeed.PlayerWithAnActiveAndAFulfilledGoalAndAStartedHunt;
        var goal = seeded.Goals[0];
        var client = Factory.CreateClientFor(seeded.UserId, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/goals/{goal.Id}", new GoalChangeDto(goal.Progress, goal.Deadline));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var gamesContext = Factory.CreateContext<GamesDbContext>();
        gamesContext.PlayerProgresses.Single(progress => progress.Id == seeded.Id)
            .Goals.Single(row => row.Id == goal.Id).Status.Should().Be(GoalStatus.Fulfilled);
        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Where(row => row.RecipientId == seeded.UserId).ToList()
            .Should().ContainSingle();
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_goal()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            $"/api/games/goals/{PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Id}",
            new GoalChangeDto(300, FutureDeadline));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_change_a_goal()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PutAsJsonAsync(
            $"/api/games/goals/{PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Id}",
            new GoalChangeDto(300, FutureDeadline));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_goal()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/games/goals/{PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_remove_a_goal()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/games/goals/{PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline.Goals[0].Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // The expiry job has no HTTP entry point; the platform calls the handler, so the test resolves it from the factory.
    [Fact]
    public async Task The_expiry_job_makes_an_active_goal_past_its_deadline_expired_and_its_owner_is_notified_once()
    {
        var seeded = PlayerProgressSeed.PlayerWithAnActiveGoalPastItsDeadline;
        var goalId = seeded.Goals[0].Id;
        using var scope = Factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetServices<IJobHandler>().OfType<GoalExpiryJobHandler>().Single();

        await handler.ExecuteAsync(goalId);

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.PlayerProgresses.Single(progress => progress.Id == seeded.Id)
            .Goals.Single(goal => goal.Id == goalId);
        stored.Status.Should().Be(GoalStatus.Expired);
        stored.ExpiredAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        using var notificationsContext = Factory.CreateContext<NotificationsDbContext>();
        notificationsContext.Notifications.Where(row => row.RecipientId == seeded.UserId).ToList()
            .Should().ContainSingle();
    }
}

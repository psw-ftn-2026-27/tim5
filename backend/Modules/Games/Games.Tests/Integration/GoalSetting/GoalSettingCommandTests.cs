using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.GoalSetting;
using Games.Domain.PlayerProgresses;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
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
    public async Task The_expiry_job_makes_an_active_goal_past_its_deadline_expired()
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
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.RacePlaying;
using Games.Application.RaceScheduling;
using Games.Domain.HuntRaces;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Domain.Jobs;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.RaceScheduling;

public class RaceSchedulingCommandTests : BaseIntegrationTest
{
    public RaceSchedulingCommandTests(GamesApiFactory factory) : base(factory) { }

    private static RaceInputDto CreateGalleriesRaceInput() =>
        new(TreasureHuntSeed.PublishedGalleriesHunt.Id, "Letnja trka galerija",
            new DateTime(2030, 6, 1, 10, 0, 0, DateTimeKind.Utc), 90, 4);

    // Starts 30 minutes later than the seeded race, so it overlaps only the race's own old time.
    private static RaceChangeDto CreateCityCenterRaceChange() =>
        new("Kasnija prolećna trka centra", new DateTime(2030, 4, 1, 10, 30, 0, DateTimeKind.Utc), 150, 8);

    [Fact]
    public async Task Administrator_schedules_a_race_that_is_stored_as_scheduled_with_the_entered_values_and_its_start_and_finish_jobs_scheduled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = CreateGalleriesRaceInput();
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var raceCountBefore = arrangeContext.HuntRaces.Count();

        var response = await client.PostAsJsonAsync("/api/games/races", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Count().Should().Be(raceCountBefore + 1);
        var stored = assertContext.HuntRaces.Single(race => race.HuntId == request.HuntId && race.Name == request.Name);
        stored.Status.Should().Be(RaceStatus.Scheduled);
        stored.Name.Should().Be(request.Name);
        stored.Schedule.StartsAt.Should().Be(request.StartsAt);
        stored.Schedule.DurationInMinutes.Should().Be(request.DurationInMinutes);
        stored.MaxTeams.Should().Be(request.MaxTeams);
        Factory.GetScheduledJob(RaceStartJobHandler.RaceStartKind, stored.Id)
            .Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, request.StartsAt));
        Factory.GetScheduledJob(RaceFinishJobHandler.RaceFinishKind, stored.Id)
            .Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, request.StartsAt.AddMinutes(request.DurationInMinutes)));
    }

    [Fact]
    public async Task Race_overlapping_another_race_of_the_hunt_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var request = new RaceInputDto(TreasureHuntSeed.PublishedCityCenterHunt.Id, "Podnevna trka centra",
            new DateTime(2030, 4, 1, 11, 0, 0, DateTimeKind.Utc), 120, 6);
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var raceCountBefore = arrangeContext.HuntRaces.Count();

        var response = await client.PostAsJsonAsync("/api/games/races", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Count().Should().Be(raceCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_schedule_a_race()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/races", CreateGalleriesRaceInput());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_schedule_a_race()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/races", CreateGalleriesRaceInput());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_changes_a_scheduled_race_and_its_new_values_are_stored_with_its_jobs_moved_to_the_new_times()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var raceId = HuntRaceSeed.ScheduledCityCenterRace.Id;
        var request = CreateCityCenterRaceChange();

        var response = await client.PutAsJsonAsync($"/api/games/races/{raceId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.HuntRaces.Single(race => race.Id == raceId);
        stored.Status.Should().Be(RaceStatus.Scheduled);
        stored.Name.Should().Be(request.Name);
        stored.Schedule.StartsAt.Should().Be(request.StartsAt);
        stored.Schedule.DurationInMinutes.Should().Be(request.DurationInMinutes);
        stored.MaxTeams.Should().Be(request.MaxTeams);
        Factory.GetScheduledJob(RaceStartJobHandler.RaceStartKind, raceId)
            .Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, request.StartsAt));
        Factory.GetScheduledJob(RaceFinishJobHandler.RaceFinishKind, raceId)
            .Should().Be(new ScheduledJobView(ScheduledJobStatus.Scheduled, request.StartsAt.AddMinutes(request.DurationInMinutes)));
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_race()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            $"/api/games/races/{HuntRaceSeed.ScheduledCityCenterRace.Id}", CreateCityCenterRaceChange());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_change_a_race()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync(
            $"/api/games/races/{HuntRaceSeed.ScheduledCityCenterRace.Id}", CreateCityCenterRaceChange());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_cancels_a_scheduled_race_and_it_is_stored_as_cancelled_with_its_start_and_finish_jobs_cancelled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var raceId = HuntRaceSeed.ScheduledCityCenterRace.Id;

        var response = await client.PostAsync($"/api/games/races/{raceId}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Single(race => race.Id == raceId).Status.Should().Be(RaceStatus.Cancelled);
        Factory.GetScheduledJob(RaceStartJobHandler.RaceStartKind, raceId)!.Status.Should().Be(ScheduledJobStatus.Cancelled);
        Factory.GetScheduledJob(RaceFinishJobHandler.RaceFinishKind, raceId)!.Status.Should().Be(ScheduledJobStatus.Cancelled);
    }

    [Fact]
    public async Task Anonymous_user_cannot_cancel_a_race()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/races/{HuntRaceSeed.ScheduledCityCenterRace.Id}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_cancel_a_race()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/races/{HuntRaceSeed.ScheduledCityCenterRace.Id}/cancel", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

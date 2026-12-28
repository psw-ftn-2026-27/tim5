using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.RaceRegistration;
using Games.Domain.TreasureHuntAttempts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.RaceRegistration;

public class RaceRegistrationCommandTests : BaseIntegrationTest
{
    public RaceRegistrationCommandTests(GamesApiFactory factory) : base(factory) { }

    private static readonly Guid LionsTeamId = HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Teams[0].Id;
    private static readonly string LionsTeamCode = HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Teams[0].Code;

    [Fact]
    public async Task Explorer_registers_a_team_that_is_stored_with_them_as_its_captain_and_with_a_code()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var raceId = HuntRaceSeed.ScheduledCityCenterRace.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var teamCountBefore = arrangeContext.HuntRaces.SelectMany(race => race.Teams).Count();

        var response = await client.PostAsJsonAsync($"/api/games/open-races/{raceId}/teams", new TeamInputDto("Orlovi"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.SelectMany(race => race.Teams).Count().Should().Be(teamCountBefore + 1);
        var stored = assertContext.HuntRaces.Single(race => race.Id == raceId).Teams.Single();
        stored.Name.Should().Be("Orlovi");
        stored.CaptainId.Should().Be(WellKnownUsers.SecondExplorer);
        stored.Members.Select(member => member.UserId).Should().Equal(WellKnownUsers.SecondExplorer);
        stored.Code.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Team_for_a_race_that_does_not_exist_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var teamCountBefore = arrangeContext.HuntRaces.SelectMany(race => race.Teams).Count();

        var response = await client.PostAsJsonAsync($"/api/games/open-races/{Guid.NewGuid()}/teams", new TeamInputDto("Orlovi"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.SelectMany(race => race.Teams).Count().Should().Be(teamCountBefore);
    }

    [Fact]
    public async Task Team_with_a_name_taken_in_the_race_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var raceId = HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var teamCountBefore = arrangeContext.HuntRaces.Single(race => race.Id == raceId).Teams.Count;

        var response = await client.PostAsJsonAsync($"/api/games/open-races/{raceId}/teams", new TeamInputDto("Lavovi"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Single(race => race.Id == raceId).Teams.Count.Should().Be(teamCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_register_a_team()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/open-races/{HuntRaceSeed.ScheduledCityCenterRace.Id}/teams", new TeamInputDto("Orlovi"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_register_a_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/open-races/{HuntRaceSeed.ScheduledCityCenterRace.Id}/teams", new TeamInputDto("Orlovi"));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Player_joins_a_team_by_its_code_and_is_stored_as_a_member_with_their_solo_attempt_interrupted()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/open-races/teams/join", new TeamCodeDto(LionsTeamCode));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var joined = await response.Content.ReadFromJsonAsync<JoinedRaceDto>(JsonOptions);
        joined!.RaceId.Should().Be(HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var team = assertContext.HuntRaces.Single(race => race.Id == HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id)
            .Teams.Single(team => team.Id == LionsTeamId);
        team.Members.Select(member => member.UserId).Should().Contain(attempt.UserId);
        assertContext.TreasureHuntAttempts.Single(stored => stored.Id == attempt.Id).Status
            .Should().Be(AttemptStatus.Interrupted);
    }

    [Fact]
    public async Task Player_with_a_code_of_no_team_joins_nothing_and_keeps_their_solo_attempt()
    {
        var attempt = TreasureHuntAttemptSeed.PlayerWithAStartedCityCenterAttempt;
        var client = Factory.CreateClientFor(attempt.UserId, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/open-races/teams/join", new TeamCodeDto("NEPOSTOJI"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHuntAttempts.Single(stored => stored.Id == attempt.Id).Status
            .Should().Be(AttemptStatus.Started);
    }

    [Fact]
    public async Task Player_already_in_the_team_is_not_added_to_it_again()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var raceId = HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var memberCountBefore = arrangeContext.HuntRaces.Single(race => race.Id == raceId)
            .Teams.Single(team => team.Id == LionsTeamId).Members.Count;

        var response = await client.PostAsJsonAsync("/api/games/open-races/teams/join", new TeamCodeDto(LionsTeamCode));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Single(race => race.Id == raceId)
            .Teams.Single(team => team.Id == LionsTeamId).Members.Count.Should().Be(memberCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_join_a_team()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/open-races/teams/join", new TeamCodeDto(LionsTeamCode));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_join_a_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/games/open-races/teams/join", new TeamCodeDto(LionsTeamCode));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Last_member_leaves_the_team_and_the_team_is_no_longer_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var raceId = HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id;

        var response = await client.PostAsync($"/api/games/open-races/{raceId}/teams/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Single(race => race.Id == raceId).Teams.Should().NotContain(team => team.Id == LionsTeamId);
    }

    [Fact]
    public async Task Leaving_a_race_that_does_not_exist_changes_no_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var teamCountBefore = arrangeContext.HuntRaces.SelectMany(race => race.Teams).Count();

        var response = await client.PostAsync($"/api/games/open-races/{Guid.NewGuid()}/teams/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.SelectMany(race => race.Teams).Count().Should().Be(teamCountBefore);
    }

    [Fact]
    public async Task Player_who_is_not_in_a_team_of_the_race_leaves_nothing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var raceId = HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var memberCountBefore = arrangeContext.HuntRaces.Single(race => race.Id == raceId)
            .Teams.Single(team => team.Id == LionsTeamId).Members.Count;

        var response = await client.PostAsync($"/api/games/open-races/{raceId}/teams/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntRaces.Single(race => race.Id == raceId)
            .Teams.Single(team => team.Id == LionsTeamId).Members.Count.Should().Be(memberCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_leave_a_team()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/open-races/{HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id}/teams/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_leave_a_team()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/games/open-races/{HuntRaceSeed.CityCenterRaceWithTheLionsTeam.Id}/teams/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

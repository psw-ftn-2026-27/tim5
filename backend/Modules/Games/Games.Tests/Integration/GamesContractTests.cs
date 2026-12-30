using FluentAssertions;
using Games.Contracts;
using Games.Domain.TreasureHuntAttempts;
using Games.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Games.Tests.Integration;

public class GamesContractTests : BaseIntegrationTest
{
    public GamesContractTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Only_hunts_that_are_not_published_are_unavailable_among_the_requested_ones()
    {
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var unavailable = await gamesApi.GetUnavailableHuntsAsync(
            [TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id, TreasureHuntSeed.PublishedCityCenterHunt.Id, Guid.NewGuid()]);

        unavailable.Should().BeEquivalentTo([TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id]);
    }

    [Fact]
    public async Task A_hunt_starts_at_its_quiz()
    {
        var hunt = TreasureHuntSeed.PublishedCityCenterHunt;
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var startLocations = await gamesApi.GetStartLocationsAsync([hunt.Id]);

        startLocations.Should().BeEquivalentTo(new Dictionary<Guid, HuntStartLocation>
        {
            [hunt.Id] = new(hunt.Id, hunt.Quiz!.Location.Latitude, hunt.Quiz.Location.Longitude)
        });
    }

    [Fact]
    public async Task Hunts_without_a_quiz_and_unknown_hunts_have_no_start_location()
    {
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var startLocations = await gamesApi.GetStartLocationsAsync([TreasureHuntSeed.DraftDanubeHuntWithoutChallenges.Id, Guid.NewGuid()]);

        startLocations.Should().BeEmpty();
    }

    [Fact]
    public async Task Every_user_who_started_a_requested_hunt_alone_or_in_a_race_shows_whether_they_completed_it()
    {
        var huntId = TreasureHuntSeed.PublishedGalleriesHunt.Id;
        var fromAttempts = TreasureHuntAttemptSeed.All
            .Where(attempt => attempt.HuntId == huntId)
            .Select(attempt => new { attempt.UserId, Completed = attempt.Status == AttemptStatus.Completed });
        var fromRaces = TeamRunSeed.All
            .Where(run => run.HuntId == huntId)
            .SelectMany(run => run.MemberIds.Select(memberId => new { UserId = memberId, Completed = run.ArrivedAt is not null }));
        var expected = fromAttempts
            .Concat(fromRaces)
            .GroupBy(played => played.UserId)
            .Select(played => new HuntUsageDto(huntId, played.Key, played.Any(one => one.Completed)))
            .ToList();
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var usage = await gamesApi.GetHuntUsageAsync([huntId, Guid.NewGuid()]);

        usage.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task No_requested_hunts_have_no_usage()
    {
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var usage = await gamesApi.GetHuntUsageAsync([]);

        usage.Should().BeEmpty();
    }
}

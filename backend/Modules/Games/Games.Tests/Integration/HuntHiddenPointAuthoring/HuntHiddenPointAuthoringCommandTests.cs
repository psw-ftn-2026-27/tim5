using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.HuntHiddenPointAuthoring;
using Games.Application.Quizzes;
using Games.Domain.Quizzes;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.HuntHiddenPointAuthoring;

public class HuntHiddenPointAuthoringCommandTests : BaseIntegrationTest
{
    public HuntHiddenPointAuthoringCommandTests(GamesApiFactory factory) : base(factory) { }

    private static HuntHiddenPointInputDto CreatePoint(Guid imageId) =>
        new(imageId, new LocationDto(45.2485, 19.8555));

    private static string PointsAddress(Guid huntId, Guid challengeId) =>
        $"/api/games/treasure-hunts/{huntId}/location-challenges/{challengeId}/hidden-points";

    [Fact]
    public async Task Administrator_adds_a_hidden_point_which_is_stored_with_its_photo_linked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challengeId = seeded.LocationChallenges[1].Id;
        var imageId = UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id;
        var request = CreatePoint(imageId);
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var pointCountBefore = arrangeContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId).HiddenPoints.Count;

        var response = await client.PostAsJsonAsync(PointsAddress(seeded.Id, challengeId), request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId);
        stored.HiddenPoints.Should().HaveCount(pointCountBefore + 1);
        stored.HiddenPoints.Single(point => point.ImageId == imageId).Location
            .Should().Be(new Location(request.Location.Latitude, request.Location.Longitude));
        assertContext.UploadedImages.Single(image => image.Id == imageId).IsLinked.Should().BeTrue();
    }

    [Fact]
    public async Task Adding_a_hidden_point_to_a_location_challenge_that_is_not_in_the_hunt_is_rejected_and_the_photo_stays_unlinked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.Id;
        var imageId = UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id;

        var response = await client.PostAsJsonAsync(PointsAddress(huntId, Guid.NewGuid()), CreatePoint(imageId));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.UploadedImages.Single(image => image.Id == imageId).IsLinked.Should().BeFalse();
    }

    [Fact]
    public async Task Adding_a_hidden_point_to_a_hunt_that_does_not_exist_is_rejected_and_the_photo_stays_unlinked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var challengeId = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[1].Id;
        var imageId = UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id;

        var response = await client.PostAsJsonAsync(PointsAddress(Guid.NewGuid(), challengeId), CreatePoint(imageId));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.UploadedImages.Single(image => image.Id == imageId).IsLinked.Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_add_a_hidden_point_to_a_hunt()
    {
        var client = Factory.CreateClient();
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.PostAsJsonAsync(PointsAddress(seeded.Id, seeded.LocationChallenges[1].Id),
            CreatePoint(UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_add_a_hidden_point_to_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;

        var response = await client.PostAsJsonAsync(PointsAddress(seeded.Id, seeded.LocationChallenges[1].Id),
            CreatePoint(UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_changes_a_hidden_point_to_a_new_photo_which_becomes_linked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challengeId = seeded.LocationChallenges[0].Id;
        var pointId = seeded.LocationChallenges[0].HiddenPoints[1].Id;
        var imageId = UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id;
        var request = CreatePoint(imageId);

        var response = await client.PutAsJsonAsync($"{PointsAddress(seeded.Id, challengeId)}/{pointId}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId)
            .HiddenPoints.Single(point => point.Id == pointId);
        stored.ImageId.Should().Be(imageId);
        stored.Location.Should().Be(new Location(request.Location.Latitude, request.Location.Longitude));
        assertContext.UploadedImages.Single(image => image.Id == imageId).IsLinked.Should().BeTrue();
    }

    [Fact]
    public async Task Changing_a_hidden_point_that_is_not_in_the_location_challenge_is_rejected_and_the_photo_stays_unlinked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var imageId = UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id;

        var response = await client.PutAsJsonAsync($"{PointsAddress(seeded.Id, seeded.LocationChallenges[0].Id)}/{Guid.NewGuid()}", CreatePoint(imageId));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.UploadedImages.Single(image => image.Id == imageId).IsLinked.Should().BeFalse();
    }

    [Fact]
    public async Task Changing_a_hidden_point_of_a_hunt_that_does_not_exist_is_rejected_and_the_photo_stays_unlinked()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var challenge = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges.LocationChallenges[0];
        var imageId = UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id;

        var response = await client.PutAsJsonAsync($"{PointsAddress(Guid.NewGuid(), challenge.Id)}/{challenge.HiddenPoints[1].Id}", CreatePoint(imageId));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.UploadedImages.Single(image => image.Id == imageId).IsLinked.Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_hidden_point_of_a_hunt()
    {
        var client = Factory.CreateClient();
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challenge = seeded.LocationChallenges[0];

        var response = await client.PutAsJsonAsync($"{PointsAddress(seeded.Id, challenge.Id)}/{challenge.HiddenPoints[1].Id}",
            CreatePoint(UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_change_a_hidden_point_of_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challenge = seeded.LocationChallenges[0];

        var response = await client.PutAsJsonAsync($"{PointsAddress(seeded.Id, challenge.Id)}/{challenge.HiddenPoints[1].Id}",
            CreatePoint(UploadedImageSeed.AdministratorsUnlinkedClockTowerPhoto.Id));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_removes_a_hidden_point_and_it_is_no_longer_in_the_location_challenge()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challengeId = seeded.LocationChallenges[0].Id;
        var pointId = seeded.LocationChallenges[0].HiddenPoints[0].Id;

        var response = await client.DeleteAsync($"{PointsAddress(seeded.Id, challengeId)}/{pointId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId)
            .HiddenPoints.Should().NotContain(point => point.Id == pointId);
    }

    [Fact]
    public async Task Removing_a_hidden_point_that_is_not_in_the_location_challenge_is_rejected_and_the_challenge_keeps_its_points()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challengeId = seeded.LocationChallenges[0].Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var pointCountBefore = arrangeContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId).HiddenPoints.Count;

        var response = await client.DeleteAsync($"{PointsAddress(seeded.Id, challengeId)}/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId)
            .HiddenPoints.Should().HaveCount(pointCountBefore);
    }

    [Fact]
    public async Task Removing_a_hidden_point_of_a_hunt_that_does_not_exist_is_rejected_and_the_point_stays()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challengeId = seeded.LocationChallenges[0].Id;
        var pointId = seeded.LocationChallenges[0].HiddenPoints[0].Id;

        var response = await client.DeleteAsync($"{PointsAddress(Guid.NewGuid(), challengeId)}/{pointId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.TreasureHunts.Single(hunt => hunt.Id == seeded.Id)
            .LocationChallenges.Single(challenge => challenge.Id == challengeId)
            .HiddenPoints.Should().Contain(point => point.Id == pointId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_hidden_point_of_a_hunt()
    {
        var client = Factory.CreateClient();
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challenge = seeded.LocationChallenges[0];

        var response = await client.DeleteAsync($"{PointsAddress(seeded.Id, challenge.Id)}/{challenge.HiddenPoints[0].Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_remove_a_hidden_point_of_a_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = TreasureHuntSeed.DraftFortressHuntWithQuizAndTwoChallenges;
        var challenge = seeded.LocationChallenges[0];

        var response = await client.DeleteAsync($"{PointsAddress(seeded.Id, challenge.Id)}/{challenge.HiddenPoints[0].Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

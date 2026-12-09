using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Discounting;
using Payment.Application.Shopping;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Domain.Jobs;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Discounting;

public class DiscountingCommandTests : BaseIntegrationTest
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    public DiscountingCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task An_author_creates_a_discount_for_their_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var dto = new SaveDiscountDto([ProductSeed.PaidTour.EntityId], 25, Today.AddDays(1), Today.AddDays(3));
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountsBefore = arrangeContext.Discounts.Count();

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var created = await response.Content.ReadFromJsonAsync<CreatedDiscountDto>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Count().Should().Be(discountsBefore + 1);
        var stored = assertContext.Discounts.Single(discount => discount.Id == created!.Id);
        stored.OwnerId.Should().Be(WellKnownUsers.Explorer);
        stored.ProductIds.Should().Equal(ProductSeed.PaidTour.EntityId);
        stored.Percentage.Value.Should().Be(25);
        stored.Period.StartDate.Should().Be(Today.AddDays(1));
        stored.Period.EndDate.Should().Be(Today.AddDays(3));
    }

    [Fact]
    public async Task Creating_a_discount_schedules_a_job_for_its_start_and_a_job_for_the_day_after_its_end()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var dto = new SaveDiscountDto([ProductSeed.PaidTour.EntityId], 25, Today.AddDays(1), Today.AddDays(3));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var created = await response.Content.ReadFromJsonAsync<CreatedDiscountDto>(JsonOptions);
        Factory.GetScheduledJob(DiscountStartJobHandler.JobKind, created!.Id).Should().Be(
            new ScheduledJobView(ScheduledJobStatus.Scheduled, Today.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)));
        Factory.GetScheduledJob(DiscountEndJobHandler.JobKind, created.Id).Should().Be(
            new ScheduledJobView(ScheduledJobStatus.Scheduled, Today.AddDays(4).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)));
    }

    [Fact]
    public async Task An_author_cannot_create_a_discount_for_a_product_already_in_an_overlapping_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var scheduled = DiscountSeed.ScheduledDiscountOfExplorer;
        var dto = new SaveDiscountDto([ProductSeed.PaidTour.EntityId], 25, scheduled.Period.EndDate, scheduled.Period.EndDate.AddDays(2));
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountsBefore = arrangeContext.Discounts.Count();

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Count().Should().Be(discountsBefore);
    }

    [Fact]
    public async Task An_author_cannot_create_a_discount_for_a_product_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var missingProductId = Guid.Parse("00000000-0000-0000-0008-000000000099");
        var dto = new SaveDiscountDto([missingProductId], 25, Today.AddDays(1), Today.AddDays(3));
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountsBefore = arrangeContext.Discounts.Count();

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Count().Should().Be(discountsBefore);
    }

    [Fact]
    public async Task An_anonymous_user_cannot_create_a_discount()
    {
        var client = Factory.CreateClient();
        var dto = new SaveDiscountDto([ProductSeed.PaidTour.EntityId], 25, Today.AddDays(1), Today.AddDays(3));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_administrator_cannot_create_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SaveDiscountDto([ProductSeed.PaidTour.EntityId], 25, Today.AddDays(1), Today.AddDays(3));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task An_author_changes_a_scheduled_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ScheduledDiscountOfExplorer.Id;
        var dto = new SaveDiscountDto(
            [ProductSeed.PaidTour.EntityId, ProductSeed.SecondPaidTour.EntityId], 35, Today.AddDays(20), Today.AddDays(25));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{discountId}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == discountId);
        stored.ProductIds.Should().BeEquivalentTo([ProductSeed.PaidTour.EntityId, ProductSeed.SecondPaidTour.EntityId]);
        stored.Percentage.Value.Should().Be(35);
        stored.Period.StartDate.Should().Be(Today.AddDays(20));
        stored.Period.EndDate.Should().Be(Today.AddDays(25));
    }

    [Fact]
    public async Task An_author_cannot_change_an_active_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var active = DiscountSeed.ActiveDiscountOfExplorer;
        var dto = new SaveDiscountDto([ProductSeed.SecondPaidTour.EntityId], 35, Today.AddDays(20), Today.AddDays(25));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{active.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == active.Id);
        stored.ProductIds.Should().Equal(active.ProductIds);
        stored.Percentage.Should().Be(active.Percentage);
        stored.Period.Should().Be(active.Period);
    }

    [Fact]
    public async Task An_author_cannot_change_another_authors_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var foreign = DiscountSeed.ScheduledDiscountOfSecondExplorer;
        var dto = new SaveDiscountDto([ProductSeed.OtherOwnersTour.EntityId], 35, Today.AddDays(20), Today.AddDays(25));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{foreign.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == foreign.Id);
        stored.ProductIds.Should().Equal(foreign.ProductIds);
        stored.Percentage.Should().Be(foreign.Percentage);
        stored.Period.Should().Be(foreign.Period);
    }

    [Fact]
    public async Task An_anonymous_user_cannot_change_a_discount()
    {
        var client = Factory.CreateClient();
        var dto = new SaveDiscountDto([ProductSeed.PaidTour.EntityId], 35, Today.AddDays(20), Today.AddDays(25));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{DiscountSeed.ScheduledDiscountOfExplorer.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_administrator_cannot_change_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SaveDiscountDto([ProductSeed.PaidTour.EntityId], 35, Today.AddDays(20), Today.AddDays(25));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{DiscountSeed.ScheduledDiscountOfExplorer.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task An_author_deletes_a_scheduled_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ScheduledDiscountOfExplorer.Id;

        var response = await client.DeleteAsync($"/api/payment/discounts/{discountId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Any(discount => discount.Id == discountId).Should().BeFalse();
    }

    [Fact]
    public async Task Deleting_a_scheduled_discount_cancels_its_start_and_end_jobs()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var startJob = PaymentJobSeed.ScheduledStartOfScheduledDiscountOfExplorer;
        var endJob = PaymentJobSeed.ScheduledEndOfScheduledDiscountOfExplorer;

        var response = await client.DeleteAsync($"/api/payment/discounts/{DiscountSeed.ScheduledDiscountOfExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        Factory.GetScheduledJob(startJob.Kind, startJob.SubjectId).Should().Be(
            new ScheduledJobView(ScheduledJobStatus.Cancelled, startJob.RunAt));
        Factory.GetScheduledJob(endJob.Kind, endJob.SubjectId).Should().Be(
            new ScheduledJobView(ScheduledJobStatus.Cancelled, endJob.RunAt));
    }

    [Fact]
    public async Task An_author_cannot_delete_an_active_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ActiveDiscountOfExplorer.Id;

        var response = await client.DeleteAsync($"/api/payment/discounts/{discountId}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Any(discount => discount.Id == discountId).Should().BeTrue();
    }

    [Fact]
    public async Task An_author_cannot_delete_another_authors_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ScheduledDiscountOfSecondExplorer.Id;

        var response = await client.DeleteAsync($"/api/payment/discounts/{discountId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Any(discount => discount.Id == discountId).Should().BeTrue();
    }

    [Fact]
    public async Task An_anonymous_user_cannot_delete_a_discount()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/payment/discounts/{DiscountSeed.ScheduledDiscountOfExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_administrator_cannot_delete_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/payment/discounts/{DiscountSeed.ScheduledDiscountOfExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task An_author_ends_an_active_discount_early()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ActiveDiscountOfExplorer.Id;

        var response = await client.PostAsync($"/api/payment/discounts/{discountId}/end", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Single(discount => discount.Id == discountId).EndedEarlyAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Ending_a_discount_early_moves_its_end_job_to_the_moment_it_was_ended()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var endJob = PaymentJobSeed.ScheduledEndOfActiveDiscountOfExplorer;

        var response = await client.PostAsync($"/api/payment/discounts/{endJob.SubjectId}/end", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var endedEarlyAt = assertContext.Discounts.Single(discount => discount.Id == endJob.SubjectId).EndedEarlyAt;
        Factory.GetScheduledJob(endJob.Kind, endJob.SubjectId).Should().Be(
            new ScheduledJobView(ScheduledJobStatus.Scheduled, endedEarlyAt!.Value));
    }

    [Fact]
    public async Task An_author_cannot_end_a_scheduled_discount_early()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ScheduledDiscountOfExplorer.Id;

        var response = await client.PostAsync($"/api/payment/discounts/{discountId}/end", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Single(discount => discount.Id == discountId).EndedEarlyAt.Should().BeNull();
    }

    [Fact]
    public async Task An_author_cannot_end_another_authors_discount_early()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ActiveDiscountOfSecondExplorer.Id;

        var response = await client.PostAsync($"/api/payment/discounts/{discountId}/end", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Single(discount => discount.Id == discountId).EndedEarlyAt.Should().BeNull();
    }

    [Fact]
    public async Task An_anonymous_user_cannot_end_a_discount_early()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/discounts/{DiscountSeed.ActiveDiscountOfExplorer.Id}/end", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_administrator_cannot_end_a_discount_early()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/discounts/{DiscountSeed.ActiveDiscountOfExplorer.Id}/end", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Shared.Jobs.Core.JobScheduling;
using Shared.Jobs.Core.JobsDemo;
using Shared.Jobs.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobScheduling;

public class JobSchedulingCommandTests : BaseIntegrationTest
{
    public JobSchedulingCommandTests(JobsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Scheduling_a_job_of_a_new_kind_and_subject_stores_a_scheduled_job()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var subjectId = Guid.NewGuid();
        var runAt = new DateTime(2030, 2, 1, 12, 0, 0, DateTimeKind.Utc);
        using var arrangeContext = Factory.CreateContext<JobsDbContext>();
        var jobCountBefore = arrangeContext.ScheduledJobs.Count();

        var response = await client.PutAsJsonAsync($"/api/platform/jobs-demo/jobs/{subjectId}", new DemoJobTimeDto(runAt));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(jobCountBefore + 1);
        var stored = assertContext.ScheduledJobs.Single(job => job.SubjectId == subjectId);
        stored.Kind.Should().Be(DemoJobHandler.DemoKind);
        stored.RunAt.Should().Be(runAt);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
        stored.ExternalJobId.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Scheduling_a_job_of_the_same_kind_and_subject_again_moves_the_existing_job_without_creating_a_new_one()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = ScheduledJobSeed.ScheduledDemoJob;
        var newRunAt = seeded.RunAt.AddDays(3);
        using var arrangeContext = Factory.CreateContext<JobsDbContext>();
        var jobCountBefore = arrangeContext.ScheduledJobs.Count();

        var response = await client.PutAsJsonAsync($"/api/platform/jobs-demo/jobs/{seeded.SubjectId}", new DemoJobTimeDto(newRunAt));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(jobCountBefore);
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.RunAt.Should().Be(newRunAt);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
        stored.ExternalJobId.Should().Be(seeded.ExternalJobId);
    }

    [Fact]
    public async Task Moving_an_executed_job_is_rejected_and_the_job_stays_unchanged()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = ScheduledJobSeed.ExecutedDemoJob;

        var response = await client.PutAsJsonAsync($"/api/platform/jobs-demo/jobs/{seeded.SubjectId}", new DemoJobTimeDto(seeded.RunAt.AddDays(3)));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.RunAt.Should().Be(seeded.RunAt);
        stored.Status.Should().Be(ScheduledJobStatus.Executed);
        stored.ExecutedAt.Should().Be(seeded.ExecutedAt);
    }

    [Fact]
    public async Task Anonymous_user_cannot_schedule_a_job()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync($"/api/platform/jobs-demo/jobs/{Guid.NewGuid()}", new DemoJobTimeDto(DateTime.UtcNow));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_schedule_a_job()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"/api/platform/jobs-demo/jobs/{Guid.NewGuid()}", new DemoJobTimeDto(DateTime.UtcNow));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Cancelling_a_job_by_its_kind_and_subject_marks_it_cancelled()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = ScheduledJobSeed.ScheduledDemoJob;

        var response = await client.DeleteAsync($"/api/platform/jobs-demo/jobs/{seeded.SubjectId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Cancelled);
        stored.ExecutedAt.Should().BeNull();
    }

    [Fact]
    public async Task Anonymous_user_cannot_cancel_a_job()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/platform/jobs-demo/jobs/{ScheduledJobSeed.ScheduledDemoJob.SubjectId}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_cancel_a_job()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync($"/api/platform/jobs-demo/jobs/{ScheduledJobSeed.ScheduledDemoJob.SubjectId}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

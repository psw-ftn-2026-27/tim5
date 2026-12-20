using System.Net;
using FluentAssertions;
using Shared.Domain.Jobs;
using Shared.Jobs.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobsOverview;

public class JobsOverviewCommandTests : BaseIntegrationTest
{
    public JobsOverviewCommandTests(JobsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Retrying_a_failed_job_returns_the_same_job_to_scheduled_without_creating_a_new_one()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var seeded = ScheduledJobSeed.FailedDemoJob;
        using var arrangeContext = Factory.CreateContext<JobsDbContext>();
        var jobCountBefore = arrangeContext.ScheduledJobs.Count();

        var response = await client.PostAsync($"/api/platform/jobs/{seeded.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(jobCountBefore);
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
        stored.ExternalJobId.Should().Be(seeded.ExternalJobId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_retry_a_job()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/platform/jobs/{ScheduledJobSeed.FailedDemoJob.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_retry_a_job()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/platform/jobs/{ScheduledJobSeed.FailedDemoJob.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}

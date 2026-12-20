using System.Net.Http.Json;
using FluentAssertions;
using Shared.Jobs.Core.JobsOverview;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobsOverview;

public class JobsOverviewQueryTests : BaseIntegrationTest
{
    public JobsOverviewQueryTests(JobsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Overview_shows_the_jobs_of_every_kind_not_only_the_demo_jobs()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var overview = await client.GetFromJsonAsync<JobsOverviewDto>("/api/platform/jobs?pageSize=100", JsonOptions);

        overview!.Jobs.Items.Select(job => job.Id).Should().BeEquivalentTo(ScheduledJobSeed.All.Select(job => job.Id));
        overview.Jobs.Items.Select(job => job.Kind).Should().Contain(RecordingJobHandler.RecordingKind);
    }
}

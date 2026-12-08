using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Domain.Jobs;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Jobs.Tests.Integration.TestFactory;

// The helpers modules use to test their jobs live on the test factory, so the action is a call to the helper, as with ExecuteJob.
public class TestFactoryJobTests : BaseIntegrationTest
{
    public TestFactoryJobTests(JobsApiFactory factory) : base(factory) { }

    [Fact]
    public void Reading_a_job_gives_its_status_and_time()
    {
        var seeded = ScheduledJobSeed.ExecutedRecordingJob;

        var found = Factory.GetScheduledJob(seeded.Kind, seeded.SubjectId);

        found.Should().Be(new ScheduledJobView(ScheduledJobStatus.Executed, seeded.RunAt));
    }

    [Fact]
    public void Reading_a_kind_and_subject_without_a_job_gives_nothing()
    {
        var subjectWithoutJobOfKind = ScheduledJobSeed.ScheduledDemoJob.SubjectId;

        var missing = Factory.GetScheduledJob(RecordingJobHandler.RecordingKind, subjectWithoutJobOfKind);

        missing.Should().BeNull();
    }

    [Fact]
    public async Task Running_a_job_handler_runs_the_handler_of_the_given_kind_and_not_another()
    {
        var seeded = ScheduledJobSeed.ScheduledRecordingJob;

        await Factory.RunJobHandlerAsync(RecordingJobHandler.RecordingKind, seeded.SubjectId);

        Factory.Services.GetRequiredService<RecordedJobCalls>().SubjectIds.Should().Equal(seeded.SubjectId);
    }
}

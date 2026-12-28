using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Shared.Jobs.Core.JobExecution;
using Shared.Jobs.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.Seeds;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobExecution;

public class JobExecutionCommandTests : BaseIntegrationTest
{
    public JobExecutionCommandTests(JobsApiFactory factory) : base(factory) { }

    // ExecuteJob has no HTTP entry point; Hangfire calls it, so the test calls the service from the factory.
    [Fact]
    public async Task Executing_a_scheduled_job_runs_the_handler_of_its_kind_and_records_the_execution()
    {
        var seeded = ScheduledJobSeed.ScheduledRecordingJob;
        using var scope = Factory.Services.CreateScope();
        var executionService = scope.ServiceProvider.GetRequiredService<JobExecutionService>();

        await executionService.ExecuteJobAsync(seeded.Kind, seeded.SubjectId);

        Factory.Services.GetRequiredService<RecordedJobCalls>().SubjectIds.Should().Contain(seeded.SubjectId);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Executed);
        stored.ExecutedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Executing_an_already_executed_job_again_does_not_run_its_handler()
    {
        var seeded = ScheduledJobSeed.ExecutedRecordingJob;
        using var scope = Factory.Services.CreateScope();
        var executionService = scope.ServiceProvider.GetRequiredService<JobExecutionService>();

        var executing = () => executionService.ExecuteJobAsync(seeded.Kind, seeded.SubjectId);

        await executing.Should().ThrowAsync<DomainException>();
        Factory.Services.GetRequiredService<RecordedJobCalls>().SubjectIds.Should().NotContain(seeded.SubjectId);
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.ExecutedAt.Should().Be(seeded.ExecutedAt);
    }

    // Hangfire retries a job whose handler threw, so the job must still be scheduled for the retry to run.
    [Fact]
    public async Task Job_whose_handler_fails_stays_scheduled_so_it_can_run_again()
    {
        var seeded = ScheduledJobSeed.ScheduledFailingRecordingJob;
        using var scope = Factory.Services.CreateScope();
        var executionService = scope.ServiceProvider.GetRequiredService<JobExecutionService>();

        var executing = () => executionService.ExecuteJobAsync(seeded.Kind, seeded.SubjectId);

        await executing.Should().ThrowAsync<InvalidOperationException>();
        using var assertContext = Factory.CreateContext<JobsDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
        stored.ExecutedAt.Should().BeNull();
    }

    // FailJob has no HTTP entry point either; Hangfire calls it once a job has used up its retries.
    [Fact]
    public async Task Recording_a_failure_turns_a_scheduled_job_into_a_failed_job()
    {
        var seeded = ScheduledJobSeed.ScheduledRecordingJob;
        using var scope = Factory.Services.CreateScope();
        var executionService = scope.ServiceProvider.GetRequiredService<JobExecutionService>();

        await executionService.FailJobAsync(seeded.Kind, seeded.SubjectId);

        using var assertContext = Factory.CreateContext<JobsDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == seeded.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Failed);
        stored.ExecutedAt.Should().BeNull();
    }
}

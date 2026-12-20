using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Xunit;

namespace Shared.Jobs.Tests.Unit.ScheduledJobs;

public class ScheduledJobTests
{
    private static readonly DateTime RunAt = new(2030, 1, 10, 9, 0, 0, DateTimeKind.Utc);

    private static ScheduledJob CreateJob() => new("test.kind", Guid.NewGuid(), RunAt, "1");

    private static ScheduledJob CreateExecutedJob()
    {
        var job = CreateJob();
        job.MarkExecuted(RunAt);
        return job;
    }

    private static ScheduledJob CreateCancelledJob()
    {
        var job = CreateJob();
        job.Cancel();
        return job;
    }

    private static ScheduledJob CreateFailedJob()
    {
        var job = CreateJob();
        job.MarkFailed();
        return job;
    }

    [Fact]
    public void Executed_job_cannot_be_rescheduled()
    {
        var job = CreateExecutedJob();

        var rescheduling = () => job.Reschedule(RunAt.AddHours(1));

        rescheduling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelled_job_cannot_be_rescheduled()
    {
        var job = CreateCancelledJob();

        var rescheduling = () => job.Reschedule(RunAt.AddHours(1));

        rescheduling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Executed_job_cannot_be_cancelled()
    {
        var job = CreateExecutedJob();

        var cancelling = () => job.Cancel();

        cancelling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelled_job_cannot_be_cancelled_again()
    {
        var job = CreateCancelledJob();

        var cancelling = () => job.Cancel();

        cancelling.Should().Throw<DomainException>();
    }

    [Fact]
    public void Executed_job_rejects_recording_another_execution()
    {
        var job = CreateExecutedJob();

        var executing = () => job.MarkExecuted(RunAt.AddMinutes(1));

        executing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelled_job_rejects_recording_an_execution()
    {
        var job = CreateCancelledJob();

        var executing = () => job.MarkExecuted(RunAt);

        executing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Failed_job_is_returned_to_scheduled_by_a_retry()
    {
        var job = CreateFailedJob();

        job.Retry();

        job.Status.Should().Be(ScheduledJobStatus.Scheduled);
    }

    [Fact]
    public void Scheduled_job_cannot_be_retried()
    {
        var job = CreateJob();

        var retrying = () => job.Retry();

        retrying.Should().Throw<DomainException>();
    }

    [Fact]
    public void Executed_job_cannot_be_retried()
    {
        var job = CreateExecutedJob();

        var retrying = () => job.Retry();

        retrying.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelled_job_cannot_be_retried()
    {
        var job = CreateCancelledJob();

        var retrying = () => job.Retry();

        retrying.Should().Throw<DomainException>();
    }

    [Fact]
    public void Executed_job_cannot_be_marked_failed()
    {
        var job = CreateExecutedJob();

        var failing = () => job.MarkFailed();

        failing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancelled_job_cannot_be_marked_failed()
    {
        var job = CreateCancelledJob();

        var failing = () => job.MarkFailed();

        failing.Should().Throw<DomainException>();
    }

    [Fact]
    public void Failed_job_cannot_be_marked_failed_again()
    {
        var job = CreateFailedJob();

        var failing = () => job.MarkFailed();

        failing.Should().Throw<DomainException>();
    }
}
